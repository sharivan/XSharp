# X1 — Boss victory flags and stage exit dispatch

X1 USA v1.0, SHA1 449A00631208FBCC8D58209E66D0D488674B7FB1. The shared boss handler sets bit 6 in the stage record before testing the low seven player HP bits. On stages 1 through 8 with surviving player HP, it increments $1F23. The active stage phase sees any nonzero latch after higher-priority checks and enters $D3=$08. This waiting phase requires bit 7, set by the departing player, before entering $D3=$0A on the normal branch. Its first subphase seeds a 60-count delay. The next subphase counts down to zero before triggering the fade and assembling all eight stage-clear bits. Only a complete mask can reach the $1F7B and $1F7C tests for the stage-zero or stage-nine setup. The boss and stage code use byte data and indexes except for explicit width changes. Stage dispatch uses the global direct page, while boss and player dispatch use their own records.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Boss record in D | +$03 | 1 | Even byte offset into the 13-word victory directory. The previous timer advances it to $16, and the final timer advances it again to $18. | `84:A66D`, `84:A9D8`, `84:A9DA`, `84:AA02`, `84:AA04` |
| Bank $7F WRAM | $E001 | 1 | Preceding countdown. The update that reaches zero seeds the next timer. | `84:A9CD`, `84:A9D2`, `84:A9D6` |
| Bank $7F WRAM | $E000 | 1 | Final delay of 30 boss-handler visits. Decrement precedes the zero test. | `84:A9DE`, `84:A9E5`, `84:A9EA`, `84:A9EE` |
| Low WRAM | $1F7A | 1 | Unsigned stage ID. The boss splits at nine. Later branches write zero, nine or eight at different points in the transition. | `84:AA06`, `84:AAD3`, `80:9C97`, `80:9C24`, `80:9D3E` |
| Low WRAM | $1F88 | 1 | First of eight tested record bytes, two-byte stride through $1F96. Bit 6 marks a cleared stage. The writer preserves the other bits. The alternate reader computes the same addresses from $1F86 + 2 times stage ID for IDs one through eight. | `84:AA12`, `84:AA15`, `84:AADC`, `84:AADF`, `80:A007` |
| Low WRAM | $0BCF | 1 | Player health byte at $0BA8 + $27. The boss ignores bit 7. The active stage phase tests the full byte for zero. | `84:AA18`, `84:AA1B`, `80:9AC2`, `80:9AC5` |
| Low WRAM | $1F23 | 1 | Shared departure latch. Both the surviving ordinary boss result and the already-cleared entrance path increment it. The active stage phase tests nonzero. The player writes $FF and the two waiting checks use bit 7. | `84:AA28`, `84:AAE3`, `81:8D23`, `80:9AEE`, `80:9B8C`, `80:9D2C` |
| Low WRAM | $1F24 | 1 | Any nonzero byte diverts from the normal frame path. A negative odd value enters post-exit phase $0A through the independent shortcut. | `80:9A91`, `80:9A94`, `80:9B05`, `80:9B07`, `80:9B08` |
| Low WRAM | $1F7F | 1 | A sign bit during the live-player check selects phase $0C before the request test. The special stage-zero route writes one. | `80:9AE2`, `80:9AE5`, `80:9C94` |
| Low WRAM | $1F7B | 1 | Route selector compared with four. It gates one helper and determines the special stage-zero branch after the eight-bit test succeeds. | `80:9BFF`, `80:9C04`, `80:9C13`, `80:9C18` |
| Low WRAM | $1F7C | 1 | Bit 6 gates the reviewed stage-nine preparation and is set when that branch runs. | `80:9C1D`, `80:9C20`, `80:9C29` |
| Low WRAM | $1FA0 | 1 | The forced transition writes $0A here. Any nonzero value suppresses the call at $80:9BF0. | `80:9B10`, `80:9BEB`, `80:9BEE` |
| Low WRAM | $1F31 | 1 | Shared byte decremented on live standard or high-stage completion. The later stage-nine branch sets six and eventually clears it. | `84:AA22`, `84:AA52`, `80:9D08`, `80:9D41` |
| Low WRAM | $1F3B | 1 | Second counter receiving the same decrement, six and zero on the shown branches. | `84:AA25`, `84:AA55`, `80:9D0B`, `80:9D44` |
| Low WRAM | $1E4D | 2 | Current integer camera X in pixels, copied to both movement boundaries for the surviving normal boss result. | `84:AA2D`, `84:AA30`, `84:AA33` |
| Low WRAM | $1E5E | 2 | Minimum camera X in pixels. | `84:AA33` |
| Low WRAM | $1E60 | 2 | Maximum camera X in pixels. | `84:AA30` |
| Low WRAM | $1E50 | 2 | Camera Y in pixels. Stage-nine preparation subtracts 256 from the saved target. The next subphase adds 32 per visit until the target is passed. | `80:9C79`, `80:9C82`, `80:9CDA`, `80:9CE0`, `80:9CF0` |
| Low WRAM | $1E6C | 2 | Companion Y word set 32 pixels further above the starting camera position and later synchronized to the target. | `80:9C89`, `80:9CF3` |
| Low WRAM | $1F81 | 1 | Checkpoint selector written as three during stage-nine preparation. | `80:9C60` |
| Global direct page | +$00 | 1 | Scratch mask for the clear-bit reduction. Stage one maps to bit 0 and stage eight to bit 7. The fade helper independently reuses this byte as its decrement. | `80:A001`, `80:A005`, `80:A00E`, `80:A014`, `80:89A3` |
| Global direct page | +$B3 | 1 | Display brightness and blanking shadow. The fade tests only the low nibble before each decrement and finishes at $80. | `80:899D`, `80:899F`, `80:89AE`, `80:89B8` |
| Global direct page | +$D2 | 1 | Even major mode offset. Zero selects $80:9550, two selects $80:9579 and four selects $80:9976. | `80:953F`, `80:9C0E`, `80:9C9C`, `80:9D47` |
| Global direct page | +$D3 | 1 | Stage-phase byte for major mode four. $04 runs active play, $06 handles zero health, $08 waits for the departing player and $0A selects the post-exit subphase. | `80:9976`, `80:9AC9`, `80:9AF5`, `80:9B9E`, `80:9B0C` |
| Global direct page | +$D4 | 1 | Even nested phase. Zero starts the wait, two counts it down, four approaches the camera target and six polls the next departure. | `80:9BA0`, `80:9BA3`, `80:9BB7`, `80:9BC9`, `80:9D06` |
| Global direct page | +$D7 | 1 | Byte countdown initialized to 60 before any decrements. On expiry it is reloaded before route selection. | `80:9BC0`, `80:9BC3`, `80:9BCD` |
| Global direct page | +$D7 | 2 | The stage-nine setup reuses the countdown and adjacent byte for the camera Y target word. | `80:9C7C`, `80:9CE3`, `80:9CEE` |
| Bank $70 | $000D | 2 | Word incremented on both zero-health and departure transitions. Its gameplay meaning is not established. | `80:9AD6`, `80:9ADB`, `80:9AF9`, `80:9AFE` |
| CPU register space | $213F | 1 | Bit 4 gates the branch after a negative departure latch. The clear-bit path enters post-exit processing. | `80:9B91`, `80:9B94`, `80:9B96` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `84:A688` | `E5 A9` | `84` | `84:A9E5` | `84:A66F` | Victory state $16 selects the final countdown in bank $84. |
| `84:A68A` | `3B AA` | `84` | `84:AA3B` | `84:A66F` | Victory state $18 selects the zero return. |
| `80:9544` | `50 95` | `80` | `80:9550` | `80:9541` | Major state zero selects the entry used after clearing both mode bytes. |
| `80:9546` | `79 95` | `80` | `80:9579` | `80:9541` | Major offset $02 selects the route used by the special zero-stage branch. |
| `80:9548` | `76 99` | `80` | `80:9976` | `80:9541` | Major offset $04 selects the seven-word stage dispatcher. |
| `80:997F` | `6A 9A` | `80` | `80:9A6A` | `80:9978` | Stage phase $04 checks the departure request after gameplay. |
| `80:9981` | `39 9B` | `80` | `80:9B39` | `80:9978` | Stage phase $06 is selected on zero health. |
| `80:9983` | `86 9B` | `80` | `80:9B86` | `80:9978` | Stage phase $08 polls the sign of the departure latch. |
| `80:9985` | `A3 9B` | `80` | `80:9BA3` | `80:9978` | Stage phase $0A selects the five-word transition directory. |
| `80:9987` | `4C 9D` | `80` | `80:9D4C` | `80:9978` | Stage phase $0C takes the alternate route selected by $1F7F. |
| `80:9BA8` | `B2 9B` | `80` | `80:9BB2` | `80:9BA5` | Subphase $00 starts the post-exit wait. |
| `80:9BAA` | `C3 9B` | `80` | `80:9BC3` | `80:9BA5` | Subphase $02 counts down before testing the clear mask. |
| `80:9BAC` | `D8 9C` | `80` | `80:9CD8` | `80:9BA5` | Subphase $04 advances camera Y. |
| `80:9BAE` | `16 9D` | `80` | `80:9D16` | `80:9BA5` | Subphase $06 polls for a negative latch after setup. |
| `80:9BB0` | `CD 9C` | `80` | `80:9CCD` | `80:9BA5` | Subphase $08 points to another countdown. Its activation is outside the ordinary route shown. |
| `80:9BD0` | `95 89` | `80` | `80:8995` | `80:9BCF` | Run the fade after the subphase countdown. |
| `80:89B2` | `0C 81` | `80` | `80:810C` | `80:89B1` | Schedule each fade step using the interval in A. |
| `80:89BB` | `00 81` | `80` | `80:8100` | `80:89BA` | Schedule the final blanking wait. |
| `80:9C0A` | `01 A0` | `80` | `80:A001` | `80:9C09` | Pack stage flags and return the result of comparing them with $FF. |
| `80:9C1B` | `8F 9C` | `80` | `80:9C8F` | `80:9C1A` | Take the special setup after a complete mask and $1F7B equal to four. |
| `80:9C90` | `3E A0` | `80` | `80:A03E` | `80:9C8F` | Call the setup helper before setting the special mode. |
| `87:963A` | `6D A6 84` | encoded | `84:A66D` | `87:9639` | Flame Mammoth's live victory call into bank $84. |
| `87:91BF` | `D3 AA 84` | encoded | `84:AAD3` | `87:91BE` | Flame Mammoth's prior-clear test. |
| `87:9655` | `98 83 82` | encoded | `82:8398` | `87:9654` | Removal on the ordinary completion branch. |
| `87:91C5` | `98 83 82` | encoded | `82:8398` | `87:91C4` | Removal after the prior-clear check. |
| `81:8D1C` | `6E 80 82` | encoded | `82:806E` | `81:8D1B` | The player uses the bounds result to publish the negative departure latch. |
| `80:9CFE` | `89 E6 80` | encoded | `80:E689` | `80:9CFD` | Initialize the player from the selected checkpoint before the next subphase. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 84:A66D

Dispatch a shared boss victory step from the actor's direct page.

```asm
; Source    M   X   Instruction       Interpretation
84:A66D   8   8   LDX $03           ; Load an even byte offset from the boss record.
84:A66F   8   8   JMP ($A672,X)     ; The bank-$84 directory has 13 word entries, from offsets $00 through $18.
```

### 84:A9E5

Wait for the last countdown and split normal stages from the fortress route.

```asm
; Source    M   X   Instruction       Interpretation
84:A9E5   8   8   LDA $7FE000       ; Read the shared byte timer from bank $7F.
84:A9E9   8   8   DEC A
84:A9EA   8   8   STA $7FE000       ; Write the decremented byte before testing it.
84:A9EE   8   8   BNE $84:AA3B      ; Nonzero returns zero through $84:AA3B. Entering with zero wraps to $FF and does not expire immediately.
84:A9F0   8   8   LDA $0BDB
84:A9F3   8   8   CMP #$04
84:A9F5   8   8   BNE $84:AA02      ; Only $0BDB equal to four selects the extra helper.
84:A9F7   8   8   REP #$10          ; Widen both indexes so Y can hold $0104.
84:A9F9   8  16   LDY #$0104
84:A9FC   8  16   JSL $828011       ; Invoke the shared service with Y=$0104.
84:AA00   8  16   SEP #$10          ; Restore byte indexes before using the stage ID.
84:AA02   8   8   INC $03           ; First of two increments that advance the actor from offset $16 to $18.
84:AA04   8   8   INC $03
84:AA06   8   8   LDA $1F7A
84:AA09   8   8   CMP #$09
84:AA0B   8   8   BCS $84:AA3E      ; Unsigned stage IDs $09 and above skip the per-stage clear bit and the ordinary departure increment.
84:AA0D   8   8   DEC A             ; Subtract one from the stage ID as a byte.
84:AA0E   8   8   ASL A             ; Double it for the two-byte stage record stride.
84:AA0F   8   8   TAX
84:AA10   8   8   LDA #$40
84:AA12   8   8   ORA $1F88,X       ; Merge bit 6 with the existing record byte, preserving every other bit.
84:AA15   8   8   STA $1F88,X       ; Write the clear bit before checking whether the player survived.
84:AA18   8   8   LDA $0BCF
84:AA1B   8   8   AND #$7F          ; Read only the low seven health bits.
84:AA1D   8   8   BEQ $84:AA38      ; If health is zero, return $80 without releasing these two counters or requesting departure.
84:AA1F   8   8   STZ $1F49         ; Clear the shared byte at $1F49.
84:AA22   8   8   DEC $1F31         ; Decrement the first shared counter.
84:AA25   8   8   DEC $1F3B         ; Decrement the second shared counter.
84:AA28   8   8   INC $1F23         ; Increment the byte at $1F23. This produces a positive request from zero, with no saturation.
84:AA2B   8   8   REP #$20
84:AA2D  16   8   LDA $1E4D         ; Read the integer camera X coordinate as a word.
84:AA30  16   8   STA $1E60         ; Set maximum camera X to the current position.
84:AA33  16   8   STA $1E5E         ; Set minimum camera X to that same word.
84:AA36  16   8   SEP #$20
84:AA38   8   8   LDA #$80          ; Return $80 on completion, even when the low seven health bits were zero.
84:AA3A   8   8   RTL
```

### 84:AA3B

Shared waiting return.

```asm
; Source    M   X   Instruction       Interpretation
84:AA3B   8   8   LDA #$00          ; Return zero. Offset $18 in the actor directory also selects this return directly.
84:AA3D   8   8   RTL
```

### 84:AA3E

Stage IDs $09 and up take a separate release path.

```asm
; Source    M   X   Instruction       Interpretation
84:AA3E   8   8   LDA $1F7A
84:AA41   8   8   CMP #$0C
84:AA43   8   8   BEQ $84:AA49      ; ID $0C skips the optional helper.
84:AA45   8   8   JSL $849FFE       ; Invoke the extra service for other high stage IDs.
84:AA49   8   8   STZ $1F49         ; Clear $1F49 as on the ordinary live-player branch.
84:AA4C   8   8   STZ $1F0C         ; Clear the shared $1F0C byte.
84:AA4F   8   8   STZ $0BD8         ; Clear $0BD8.
84:AA52   8   8   DEC $1F31         ; Release $1F31.
84:AA55   8   8   DEC $1F3B         ; Release $1F3B.
84:AA58   8   8   DEC $1F1A         ; Release the additional $1F1A counter.
84:AA5B   8   8   LDA #$04
84:AA5D   8   8   STA $1F10         ; Write $04 to $1F10 instead of incrementing $1F23.
84:AA60   8   8   LDA #$80          ; Report completion to the caller.
84:AA62   8   8   RTL
```

### 84:AAD3

Check the already-set stage bit on a separate entrance path.

```asm
; Source    M   X   Instruction       Interpretation
84:AAD3   8   8   LDA $1F7A
84:AAD6   8   8   CMP #$09
84:AAD8   8   8   BCS $84:AAE9      ; Reject IDs $09 and higher.
84:AADA   8   8   ASL A             ; Double the stage byte directly. For IDs 1 through 8 the base $1F86 compensates for the earlier writer's one-based indexing.
84:AADB   8   8   TAX
84:AADC   8   8   LDA $1F86,X       ; Read the same record byte that the victory path updates for these eight IDs.
84:AADF   8   8   AND #$40
84:AAE1   8   8   BEQ $84:AAE9      ; If bit 6 is clear, do not request a departure.
84:AAE3   8   8   INC $1F23         ; Increment the same shared request byte, without writing the clear bit or testing HP here.
84:AAE6   8   8   LDA #$01          ; Report one to the caller.
84:AAE8   8   8   RTL
```

### 84:AAE9

No prior-clear request.

```asm
; Source    M   X   Instruction       Interpretation
84:AAE9   8   8   LDA #$00          ; Return zero for a missing bit or a stage ID at least nine.
84:AAEB   8   8   RTL
```

### 87:9639

Flame Mammoth checks the common victory return.

```asm
; Source    M   X   Instruction       Interpretation
87:9639   8   8   JSL $84A66D       ; Call the shared phase dispatcher with the boss still selected by D.
87:963D   8   8   BPL $87:9658      ; A clear sign bit keeps the boss on the waiting branch.
87:963F   8   8   LDA $1F7A
87:9642   8   8   CMP #$09
87:9644   8   8   BCC $87:9654      ; A negative result with stage ID below nine leads directly to retirement.
```

### 87:9654

Release the defeated boss.

```asm
; Source    M   X   Instruction       Interpretation
87:9654   8   8   JML $828398       ; Tail-call the common object removal routine.
```

### 87:91BE

Flame Mammoth checks an already-cleared stage on entry.

```asm
; Source    M   X   Instruction       Interpretation
87:91BE   8   8   JSL $84AAD3       ; Test the stage record before continuing this encounter.
87:91C2   8   8   BEQ $87:91C8      ; Zero proceeds with the ordinary setup.
87:91C4   8   8   JML $828398       ; A prior-clear request retires this boss immediately.
```

### 84:A9CD

Arm the final delay on the preceding phase's last update.

```asm
; Source    M   X   Instruction       Interpretation
84:A9CD   8   8   LDA $7FE001
84:A9D1   8   8   DEC A
84:A9D2   8   8   STA $7FE001       ; Store the decremented preceding timer.
84:A9D6   8   8   BNE $84:A9E2      ; Return zero while it remains nonzero.
84:A9D8   8   8   INC $03           ; The two increments move to the next word offset.
84:A9DA   8   8   INC $03
84:A9DC   8   8   LDA #$1E
84:A9DE   8   8   STA $7FE000       ; Arm the $7F:E000 timer at 30 without decrementing it on this call.
84:A9E2   8   8   LDA #$00          ; Report that the boss sequence is still waiting.
84:A9E4   8   8   RTL
```

### 80:953F

Stage-mode dispatch with byte indexes and the global direct page.

```asm
; Source    M   X   Instruction       Interpretation
80:953F   8   8   LDX $D2           ; Read the even major mode offset.
80:9541   8   8   JMP ($9544,X)     ; Offset $04 selects $80:9976 from a six-word program-bank table.
```

### 80:9976

Select one of seven stage phases.

```asm
; Source    M   X   Instruction       Interpretation
80:9976   8   8   LDX $D3           ; The phase byte already encodes a byte offset.
80:9978   8   8   JMP ($997B,X)     ; The $04, $08 and $0A entries lead to play, departure waiting and post-exit selection.
```

### 80:9A91

Prioritize the diversion and full-byte health test during active play.

```asm
; Source    M   X   Instruction       Interpretation
80:9A91   8   8   LDA $1F24
80:9A94   8   8   BNE $80:9B05      ; Nonzero $1F24 diverts before the normal actor update and exit check.
80:9A96   8   8   JSL $849086       ; Advance the game RNG on this path.
80:9A9A   8   8   JSR $D203         ; Run the common actor update.
80:9A9D   8   8   JSR $DC4C         ; Call the stage update helper.
80:9AA0   8   8   JSR $9E7E         ; Call the shared post-update routine.
80:9AA3   8   8   JSR $D585         ; Finish the ordinary update before testing the transition gates.
80:9AA6   8   8   LDA $1F30
80:9AA9   8   8   CMP #$80
80:9AAB   8   8   BNE $80:9AB4      ; Only exact value $80 consumes the pending change here.
80:9AAD   8   8   STZ $1F30         ; Clear the pending byte.
80:9AB0   8   8   LDA #$0F
80:9AB2   8   8   STA $B3           ; Restore the shadow value $0F.
80:9AB4   8   8   LDA $1F30
80:9AB7   8   8   BEQ $80:9AC2      ; Zero skips the alternate shadow write.
80:9AB9   8   8   LDA #$80
80:9ABB   8   8   STA $1F30         ; Turn another nonzero value into $80 for the next check.
80:9ABE   8   8   LDA #$0E
80:9AC0   8   8   STA $B3           ; Set the shadow to $0E.
80:9AC2   8   8   LDA $0BCF         ; The phase selector tests the full health byte, unlike the victory producer that masks it to seven bits.
80:9AC5   8   8   BNE $80:9AE2      ; Any nonzero value skips the death branch.
80:9AC7   8   8   LDA #$06
80:9AC9   8   8   STA $D3           ; A zero health byte selects phase $06 before testing the departure request.
80:9ACB   8   8   REP #$20
80:9ACD  16   8   STZ $0BDE         ; Clear the first of three input words.
80:9AD0  16   8   STZ $0BE0         ; Clear the second input word.
80:9AD3  16   8   STZ $0BE2         ; Clear the third input word.
80:9AD6  16   8   LDA $70000D
80:9ADA  16   8   INC A
80:9ADB  16   8   STA $70000D       ; Update the same long-address word as the departure branch.
80:9ADF  16   8   SEP #$20
80:9AE1   8   8   RTS
```

### 80:9AE2

Check the high-priority alternate route before departure.

```asm
; Source    M   X   Instruction       Interpretation
80:9AE2   8   8   LDA $1F7F
80:9AE5   8   8   BPL $80:9AEE      ; A nonnegative $1F7F allows the normal exit request check.
80:9AE7   8   8   LDA #$0C
80:9AE9   8   8   STA $D3           ; A negative $1F7F selects $0C instead.
80:9AEB   8   8   STZ $D4           ; Clear its subphase.
80:9AED   8   8   RTS
```

### 80:9AEE

Select departure waiting on any nonzero request.

```asm
; Source    M   X   Instruction       Interpretation
80:9AEE   8   8   LDA $1F23         ; Read the departure latch after the higher-priority tests.
80:9AF1   8   8   BEQ $80:9B04      ; Zero leaves the stage phase unchanged. Either a positive or negative byte advances.
80:9AF3   8   8   LDA #$08
80:9AF5   8   8   STA $D3           ; Select phase $08 without clearing $D4 yet.
80:9AF7   8   8   REP #$20
80:9AF9  16   8   LDA $70000D       ; Read the word at the explicitly banked address.
80:9AFD  16   8   INC A
80:9AFE  16   8   STA $70000D       ; Increment that word once on this transition.
80:9B02  16   8   SEP #$20          ; Restore byte data for the stage dispatcher.
80:9B04   8   8   RTS
```

### 80:9B05

Separate forced route into the post-exit selector.

```asm
; Source    M   X   Instruction       Interpretation
80:9B05   8   8   BPL $80:9B36      ; The branch from $80:9A94 preserves the sign of $1F24. A positive value takes a different path.
80:9B07   8   8   LSR A
80:9B08   8   8   BCC $80:9B14      ; An even negative value also bypasses this shortcut.
80:9B0A   8   8   LDA #$0A
80:9B0C   8   8   STA $D3           ; Only a negative odd value selects $0A here without waiting for the player.
80:9B0E   8   8   STZ $D4           ; Start at subphase zero.
80:9B10   8   8   STA $1FA0         ; Set $1FA0 to the same value, later used to skip a call at $80:9BF0.
80:9B13   8   8   RTS
```

### 80:9B86

Poll the signed departure latch after two common calls.

```asm
; Source    M   X   Instruction       Interpretation
80:9B86   8   8   JSR $D203         ; Continue the common actor update during phase $08.
80:9B89   8   8   JSR $D585         ; Run the shared end-of-update helper before sampling the latch.
80:9B8C   8   8   LDA $1F23
80:9B8F   8   8   BPL $80:9BA2      ; Any nonnegative byte, including zero, returns without advancing this phase.
80:9B91   8   8   LDA $213F         ; Read the hardware register only after a negative latch.
80:9B94   8   8   BIT #$10
80:9B96   8   8   BEQ $80:9B9C      ; With bit 4 clear the stage advances normally.
80:9B98   8   8   JML $808016       ; If bit 4 is set, transfer to $80:8016.
```

### 80:9B9C

Start post-exit processing.

```asm
; Source    M   X   Instruction       Interpretation
80:9B9C   8   8   LDA #$0A
80:9B9E   8   8   STA $D3           ; Set phase $0A.
80:9BA0   8   8   STZ $D4           ; Clear the nested selector to enter its first word.
80:9BA2   8   8   RTS               ; The nonnegative waiting branch also returns here without either write.
```

### 80:9BA3

Dispatch the post-exit subphase.

```asm
; Source    M   X   Instruction       Interpretation
80:9BA3   8   8   LDX $D4           ; Read an even byte offset.
80:9BA5   8   8   JMP ($9BA8,X)     ; Five words at $80:9BA8 cover offsets $00 through $08.
```

### 80:9BB2

Set the first post-departure countdown.

```asm
; Source    M   X   Instruction       Interpretation
80:9BB2   8   8   STZ $1F82         ; Clear $1F82.
80:9BB5   8   8   LDA #$02
80:9BB7   8   8   STA $D4           ; Select subphase $02.
80:9BB9   8   8   LDY #$02
80:9BBB   8   8   JSR $8873         ; Issue the common command with Y=2.
80:9BBE   8   8   LDA #$3C
80:9BC0   8   8   STA $D7           ; Seed the byte countdown with 60 and return. There is no decrement on this dispatch.
80:9BC2   8   8   RTS
```

### 80:9BC3

Wait for the countdown, reset scene state and select the return route.

```asm
; Source    M   X   Instruction       Interpretation
80:9BC3   8   8   DEC $D7           ; Decrement once per visit to subphase $02.
80:9BC5   8   8   BNE $80:9BC2      ; A nonzero remainder branches to the previous handler's return.
80:9BC7   8   8   LDA #$04
80:9BC9   8   8   STA $D4           ; Select subphase $04 before further route tests.
80:9BCB   8   8   LDA #$3C
80:9BCD   8   8   STA $D7           ; Reload $D7 with 60. The stage-nine preparation can repurpose it as a word later.
80:9BCF   8   8   JSR $8995         ; Run the fade helper only after the 60th decrement.
80:9BD2   8   8   STZ $0BA1         ; Clear $0BA1.
80:9BD5   8   8   LDX #$00
80:9BD7   8   8   JSR $8B90         ; Reset the first indexed group.
80:9BDA   8   8   LDX #$01
80:9BDC   8   8   JSR $8B90         ; Reset the second group.
80:9BDF   8   8   JSR $891B         ; Run the first common reset step.
80:9BE2   8   8   JSR $DB55         ; Continue the reset sequence.
80:9BE5   8   8   JSR $8BCB         ; Run the third reset helper.
80:9BE8   8   8   JSR $8A45         ; Complete this reset pass.
80:9BEB   8   8   LDA $1FA0
80:9BEE   8   8   BNE $80:9BF3      ; The forced route's nonzero $1FA0 skips the next call.
80:9BF0   8   8   JSR $ABB0         ; Call the optional stage-completion helper only with $1FA0 clear.
80:9BF3   8   8   JSR $891B         ; Repeat the common four-call reset sequence.
80:9BF6   8   8   JSR $DB55         ; Second reset step.
80:9BF9   8   8   JSR $8BCB         ; Third reset step.
80:9BFC   8   8   JSR $8A45         ; Last reset step before choosing the destination.
80:9BFF   8   8   LDA $1F7B
80:9C02   8   8   CMP #$04
80:9C04   8   8   BEQ $80:9C09      ; Value four bypasses the conditional $EFD4 call.
80:9C06   8   8   JSR $EFD4         ; Run the conditional helper on other values.
80:9C09   8   8   JSR $A001         ; Check the stage records before selecting the next major mode.
80:9C0C   8   8   BEQ $80:9C13      ; Equality with $FF means all eight clear bits were set. Only then test the additional progression bytes.
80:9C0E   8   8   STZ $D2           ; Clear the major mode. The bit-6 branch at $80:9C20 also rejoins here.
80:9C10   8   8   STZ $D3           ; Clear the stage phase. This short return does not clear $D4.
80:9C12   8   8   RTS
```

### 80:9C13

Handle the special progression value.

```asm
; Source    M   X   Instruction       Interpretation
80:9C13   8   8   LDA $1F7B
80:9C16   8   8   CMP #$04
80:9C18   8   8   BNE $80:9C1D      ; All values except four continue to the one-time flag test.
80:9C1A   8   8   JMP $9C8F         ; Value four transfers to the special mode selection at $80:9C8F.
```

### 80:9C1D

Prepare stage $09 only when the progression bit is still clear.

```asm
; Source    M   X   Instruction       Interpretation
80:9C1D   8   8   BIT $1F7C
80:9C20   8   8   BVS $80:9C0E      ; Bit 6 already set goes back to the two-byte mode reset.
80:9C22   8   8   LDA #$09
80:9C24   8   8   STA $1F7A         ; Store stage ID $09.
80:9C27   8   8   LDA #$40
80:9C29   8   8   TSB $1F7C         ; Set bit 6 in $1F7C without disturbing other bits.
80:9C2C   8   8   STZ $1F08         ; Clear $1F08.
80:9C2F   8   8   LDX #$00
80:9C31   8   8   JSR $8B90         ; Reset indexed group zero.
80:9C34   8   8   LDX #$01
80:9C36   8   8   JSR $8B90         ; Reset indexed group one.
80:9C39   8   8   LDY #$12
80:9C3B   8   8   JSL $828011       ; Invoke the common setup service.
80:9C3F   8   8   LDY #$20
80:9C41   8   8   JSR $B301         ; Submit the initial setup selector.
80:9C44   8   8   JSR $891B         ; Begin another shared reset pass.
80:9C47   8   8   JSR $DB55         ; Second reset step.
80:9C4A   8   8   JSR $8BCB         ; Third reset step.
80:9C4D   8   8   JSR $8A45         ; Finish the reset pass.
80:9C50   8   8   JSR $8100         ; Call the synchronization service.
80:9C53   8   8   LDA $1F7A
80:9C56   8   8   ASL A
80:9C57   8   8   CLC
80:9C58   8   8   ADC #$04          ; Compute twice the stage number plus four.
80:9C5A   8   8   TAY
80:9C5B   8   8   JSR $B301         ; Submit the resulting stage selector in Y.
80:9C5E   8   8   LDA #$03
80:9C60   8   8   STA $1F81         ; Select checkpoint index three.
80:9C63   8   8   JSR $8100         ; Synchronize before the stage setup calls.
80:9C66   8   8   JSR $DB70         ; Run the first stage setup helper.
80:9C69   8   8   JSR $9DB4         ; Run the second setup helper.
80:9C6C   8   8   LDA #$04
80:9C6E   8   8   STA $1F12         ; Set $1F12 to four.
80:9C71   8   8   STA $1F11         ; Set $1F11 to the same value.
80:9C74   8   8   JSR $8100         ; Synchronize before reading the camera position.
80:9C77   8   8   REP #$20
80:9C79  16   8   LDA $1E50
80:9C7C  16   8   STA $D7           ; Save the target camera Y as a word, replacing the byte countdown.
80:9C7E  16   8   SEC
80:9C7F  16   8   SBC #$0100
80:9C82  16   8   STA $1E50         ; Start $0100 pixels above the saved camera Y.
80:9C85  16   8   SEC
80:9C86  16   8   SBC #$0020
80:9C89  16   8   STA $1E6C         ; Position the secondary word a further $20 pixels above that.
80:9C8C  16   8   SEP #$20
80:9C8E   8   8   RTS
```

### 81:8D17

Bridge the out-of-bounds player result to the stage poll.

```asm
; Source    M   X   Instruction       Interpretation
81:8D17   8   8   JSL $82820A       ; Advance the rising player.
81:8D1B   8   8   JSL $82806E       ; Test the viewport limits.
81:8D1F   8   8   BCC $81:8D16      ; A clear carry returns without replacing the request.
81:8D21   8   8   LDA #$FF
81:8D23   8   8   STA $1F23         ; Write $FF directly. The next stage poll tests the sign bit, not an exact comparison with $FF.
81:8D26   8   8   JMP $96C2         ; Continue through the player cleanup tail.
```

### 80:A001

Pack the eight stage clear bits into a byte and compare with $FF.

```asm
; Source    M   X   Instruction       Interpretation
80:A001   8   8   STZ $00           ; Clear the temporary bit mask.
80:A003   8   8   LDX #$0E          ; Begin at offset 14, the eighth two-byte record.
80:A005   8   8   ASL $00           ; Shift earlier decisions toward bit 7.
80:A007   8   8   BIT $1F88,X       ; A byte BIT copies bit 6 of the indexed stage record into V.
80:A00A   8   8   BVC $80:A010      ; Leave the new low bit clear when this stage has no clear bit.
80:A00C   8   8   LDA #$01
80:A00E   8   8   TSB $00           ; Otherwise OR one into the current mask.
80:A010   8   8   DEX
80:A011   8   8   DEX               ; The second decrement advances to the preceding record.
80:A012   8   8   BPL $80:A005      ; Iterate through offsets $0E, $0C, $0A, $08, $06, $04, $02 and $00.
80:A014   8   8   LDA $00
80:A016   8   8   CMP #$FF          ; Return Z set only for all eight bits. Mask bit zero corresponds to stage one.
80:A018   8   8   RTS
```

### 80:9C8F

Select the stage-zero setup when all clear bits are set and the route byte equals four.

```asm
; Source    M   X   Instruction       Interpretation
80:9C8F   8   8   JSR $A03E         ; Call the special setup service.
80:9C92   8   8   LDA #$01
80:9C94   8   8   STA $1F7F         ; Set the route byte at $1F7F to one.
80:9C97   8   8   STZ $1F7A         ; Select stage zero.
80:9C9A   8   8   LDA #$02
80:9C9C   8   8   STA $D2           ; Change major mode to $02.
80:9C9E   8   8   LDA #$16
80:9CA0   8   8   STA $D3           ; Set its phase to $16.
80:9CA2   8   8   RTS
```

### 80:9CD8

Approach the saved stage-nine camera position.

```asm
; Source    M   X   Instruction       Interpretation
80:9CD8   8   8   REP #$21          ; Select 16-bit addition and clear carry together.
80:9CDA  16   8   LDA $1E50
80:9CDD  16   8   ADC #$0020        ; Move camera Y by 32 pixels.
80:9CE0  16   8   STA $1E50         ; Write the new word before checking the saved target.
80:9CE3  16   8   CMP $D7
80:9CE5  16   8   BEQ $80:9CE9      ; Equality follows the update-only path, not the completion path.
80:9CE7  16   8   BPL $80:9CEE      ; A positive nonzero subtraction reaches the clamp.
80:9CE9  16   8   SEP #$20
80:9CEB   8   8   JMP $DC4C         ; Submit the update on below-target and equal-target passes.
```

### 80:9CEE

Clamp the camera and initialize the next actor with the player direct page.

```asm
; Source    M   X   Instruction       Interpretation
80:9CEE  16   8   LDA $D7           ; Read the saved target as a word. This branch bypasses SEP at $80:9CE9.
80:9CF0  16   8   STA $1E50         ; Snap the camera to the saved target.
80:9CF3  16   8   STA $1E6C         ; Copy that same word to the secondary position.
80:9CF6  16   8   SEP #$20
80:9CF8   8   8   PHD               ; Save the global direct page.
80:9CF9   8   8   PEA $0BA8
80:9CFC   8   8   PLD               ; Select the player record at $0BA8.
80:9CFD   8   8   JSL $80E689       ; Load the player placement from the selected checkpoint with D=$0BA8.
80:9D01   8   8   PLD               ; Restore the global direct page before selecting the next subphase.
80:9D02   8   8   SEP #$20
80:9D04   8   8   LDA #$06
80:9D06   8   8   STA $D4           ; Select nested phase $06.
80:9D08   8   8   STA $1F31         ; Write six to $1F31.
80:9D0B   8   8   STA $1F3B         ; Write six to $1F3B.
```

### 80:9D16

Poll the departure byte again after the stage-nine setup.

```asm
; Source    M   X   Instruction       Interpretation
80:9D16   8   8   INC $0B9C         ; Advance the stage clock.
80:9D19   8   8   LDA #$00
80:9D1B   8   8   STA $1E68         ; Clear the low byte of the setup word.
80:9D1E   8   8   LDA #$05
80:9D20   8   8   STA $1E69         ; The high byte makes the combined value $0500.
80:9D23   8   8   JSR $E559         ; Run the stage helper.
80:9D26   8   8   JSR $D203         ; Run the common actor update.
80:9D29   8   8   JSR $D585         ; Run the shared end-of-update helper.
80:9D2C   8   8   LDA $1F23
80:9D2F   8   8   BPL $80:9D4B      ; A nonnegative request waits in this subphase.
80:9D31   8   8   LDY #$02
80:9D33   8   8   JSR $8873         ; Run the transition command on a negative latch.
80:9D36   8   8   JSR $8995         ; Invoke the fade helper.
80:9D39   8   8   STZ $0BA1         ; Clear $0BA1.
80:9D3C   8   8   LDA #$08
80:9D3E   8   8   STA $1F7A         ; Write stage ID $08 after this branch.
80:9D41   8   8   STZ $1F31         ; Clear the first shared counter.
80:9D44   8   8   STZ $1F3B         ; Clear the second shared counter.
80:9D47   8   8   STZ $D2           ; Return to major mode zero.
80:9D49   8   8   STZ $D3           ; Reset the stage phase to zero.
80:9D4B   8   8   RTS
```

### 80:8995

Reduce the display shadow in steps before the route selection.

```asm
; Source    M   X   Instruction       Interpretation
80:8995   8   8   SEP #$10          ; Select byte indexes.
80:8997   8   8   LDX #$02          ; Supply the wait helper with a two-count interval.
80:8999   8   8   LDY #$01          ; Use a decrement of one.
80:899B   8   8   SEP #$30          ; Force byte mode at the loop head.
80:899D   8   8   LDA $B3
80:899F   8   8   AND #$0F
80:89A1   8   8   BEQ $80:89B6      ; Skip the subtraction when the low nibble is already zero.
80:89A3   8   8   STY $00           ; Copy the step size to temporary storage.
80:89A5   8   8   LDA $B3
80:89A7   8   8   SEC
80:89A8   8   8   SBC $00           ; Subtract the step from the whole byte.
80:89AA   8   8   BPL $80:89AE      ; A nonnegative result bypasses the zero clamp.
80:89AC   8   8   LDA #$00
80:89AE   8   8   STA $B3           ; Publish the reduced shadow byte.
80:89B0   8   8   TXA
80:89B1   8   8   JSR $810C         ; Run the wait service with the X interval transferred to A.
80:89B4   8   8   BRA $80:899B      ; Continue until the low nibble is zero.
```

### 80:89B6

Finish the fade.

```asm
; Source    M   X   Instruction       Interpretation
80:89B6   8   8   LDA #$80
80:89B8   8   8   STA $B3           ; Write the forced-blank value $80.
80:89BA   8   8   JMP $8100         ; Tail-call the synchronization service.
```

### 80:9A6A

Enter active stage phase $04.

```asm
; Source    M   X   Instruction       Interpretation
80:9A6A   8   8   INC $0B9C         ; Advance the stage clock.
80:9A6D   8   8   LDA $1F7F
80:9A70   8   8   BNE $80:9A75      ; Skip the stage helper on a nonzero route byte.
80:9A72   8   8   JSR $E559         ; Call the stage helper when this byte is zero.
80:9A75   8   8   LDA $1F9F
80:9A78   8   8   BPL $80:9A91      ; Skip the conditional input changes unless the sign bit is set.
80:9A7A   8   8   LDA $0B9C
80:9A7D   8   8   AND #$80
80:9A7F   8   8   BEQ $80:9A91      ; The stage clock's upper half is also required.
80:9A81   8   8   JSL $849086       ; Advance the RNG for this conditional path.
80:9A85   8   8   TSB $0BDE         ; Set the selected bits in the first input byte.
80:9A88   8   8   TSB $0BDF         ; Apply the same mask to its high byte.
80:9A8B   8   8   TSB $0BE2         ; Apply it to the second input pair.
80:9A8E   8   8   TSB $0BE3         ; Set the remaining high byte before checking the diversion.
```

## Sources

- `docs/bosses/review/X1-LaunchOctopus.md`
- `docs/parity/native-code/x1/x1-player-states.md`
- `docs/parity/native-code/x1/x1-stage-variant.md`
- `XSharp/Engine/Entities/PlayerX1Victory.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp.Tests/BossVictoryTests.cs`
- `docs/parity/native-code/x1/x1-checkpoint-loader.md`
- `docs/parity/native-code/x1/x1-interrupts.md`
- `docs/parity/native-code/x1/x1-flame-mammoth.md`

## Open questions

- This is static evidence for X1 USA v1.0. Address aliases use the program banks of the reviewed call paths. The player exit implementation also contains references to another revision. No cross-revision address equivalence, emulator timing or complete level run was checked.
- The boss record update and prior-clear lookup coincide for stages 1 through 8. The writer decrements the stage byte before doubling and has no explicit zero exclusion. Its arithmetic for stage zero is outside the eight-record interpretation. A normal stage-zero encounter calling this shared handler is unproven.
- PlayerX1Victory.cs hides the player, waits on a 31-count Gone timer and calls BaseEngine.OnPlayerTeleported, which starts a 60-count fade. The native path illustrated here waits on a separate 60-count stage timer before reducing brightness with scheduler waits. These are different phase boundaries. They do not establish a difference in overall elapsed frames without tracing dispatch cadence and rendering.
- The branch through $80:9C09 runs after other setup calls. It uses the stage bits as they exist at that moment. This review does not establish every writer of $1F7B, $1F7C, $1F7F, $1FA0 or $1F23, nor the purpose of the word at $70:000D.
- The later $80:9D2C poll also requires a negative latch. The precise point when the preceding request is reset or replaced during setup remains open. Separate demonstration, event and forced-exit routes are not interchangeable with the ordinary boss path.
- The branch through $80:9131 belongs to a different dispatcher from the reviewed $80:9976 stage phases. It is excluded here. Route selection at $80:9C09 is distinct from the subsequent Stage Select input logic.

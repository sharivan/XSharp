# X1 — Boomer Kuwanger horn launch, steering and catch

Static X1 USA 1.0 code, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Hostile ID $1B is created dynamically by type 3 ID $05, placed at stage 07 index 81 (1920,40) and stage 09 index 93 (4224,296). A consumed throw marker can allocate one horn. The launch copies integer X and Y minus 24 and retains the slot fractions. The next eligible horn call aims at the player without moving. After forty straight moves, the horn turns by at most one of 32 headings per call toward the owner Y minus 16. Both integer errors must be below six after motion. The normal projectile pass precedes the body. The body runs its current action before consuming a return, clearing the horn-away byte and restoring the script countdown.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Controller direct page | +$00 | 1 | The producer activates a free hostile slot with one. The restricted traversal skips its controller while the sign remains clear. | `87:8E1D`, `80:D4AB`, `80:D4C8`, `80:D4CC`, `82:83A5` |
| Controller direct page | +$01 | 1 | Byte offsets zero, two and four select setup, straight flight and steering. The allocator only accepts a zero leading word, so activation leaves this state zero. | `82:835D`, `83:AB6E`, `83:AB70`, `83:ABB5`, `83:ABCF`, `82:83A5` |
| Controller direct page | +$04 | 3 | Fraction followed by integer X. The producer copies only the integer word. Horizontal displacement adds signed speed at fractional precision. | `87:8E29`, `82:820D`, `82:8211`, `82:821E`, `83:AC2D` |
| Controller direct page | +$07 | 3 | Fraction followed by integer Y. Spawn uses parent Y minus 24, while steering uses parent Y minus 16. The integrator subtracts signed upward speed. | `87:8E2F`, `87:8E32`, `82:8223`, `82:8227`, `82:823A`, `83:ABEB`, `83:AC41` |
| Controller direct page | +$0A | 1 | Hostile ID $1B in the $80:F793 directory. It has no independent type in the stage placement inventory. | `87:8E22`, `80:D4F9`, `80:D4FB`, `80:D4FD` |
| Controller direct page | +$0C | 2 | Runtime parent address obtained from the parent direct page. The early health check reads indirectly through it, and steering reloads the full slot in X. There is no additional ID or generation check in this controller. | `87:8E35`, `87:8E36`, `83:AB5A`, `83:ABDF`, `83:AC2B` |
| Controller direct page | +$0E | 1 | Presentation marker. Dispatch clears bit seven. The contact service tests the remaining byte before the display gate updates it. | `80:D4D3`, `80:D4F7`, `84:9B09`, `82:80D6`, `82:80DD` |
| Controller direct page | +$0F | 1 | High script flag permits request $51 on entry, after parent health and before the current state script tick. No local clear accompanies the request. | `83:AB64`, `83:AB66`, `83:AB6A`, `84:8F44`, `82:83A9` |
| Controller direct page | +$11 | 1 | Attribute byte copied from the long-address runtime table at $7F:8369. | `83:ABA3`, `83:ABA7` |
| Controller direct page | +$13 | 1 | Countdown to the next script record, distinct from +$38. A new record reloads the byte. | `84:8EEE`, `84:8EF0`, `84:8F3E` |
| Controller direct page | +$14 | 2 | Current script offset. Expiration advances by three bytes and optionally follows a relative displacement. | `84:8EF8`, `84:8EFA`, `84:8F01`, `84:8F03`, `84:8F38` |
| Controller direct page | +$16 | 1 | Group $75 used to install selector $16. The script installer indexes a three-byte directory by group. | `83:ABAB`, `83:ABAF`, `84:8F0E`, `84:8F18` |
| Controller direct page | +$18 | 1 | Runtime resource byte copied from $7F:8269. | `83:AB9D`, `83:ABA1` |
| Controller direct page | +$1A | 2 | Signed 8.8 horizontal velocity. The setup and steering paths both double the first vector word. | `83:AB86`, `83:AB8A`, `83:AC1B`, `83:AC1F`, `82:820F` |
| Controller direct page | +$1C | 2 | Signed 8.8 upward velocity. The second vector word is doubled and then subtracted from Y during the move. | `83:AB8C`, `83:AB90`, `83:AC21`, `83:AC25`, `82:8225` |
| Controller direct page | +$20 | 2 | Common bank $86 contact record at $C319. Zero center offsets and two half sizes of five pixels. This geometry is separate from the parent return test. | `83:AB92`, `83:AB95`, `83:ABBD`, `83:AC39`, `83:AC4E` |
| Controller direct page | +$22 | 4 | Normal traversal stores pre-dispatch integer X and Y. Restricted negative slots do not receive the snapshot. | `80:D4ED`, `80:D4F1`, `80:D4CE` |
| Controller direct page | +$26 | 1 | Contact value two. The body test also checks the other gates before applying a reaction. | `83:ABB9`, `83:ABBD`, `83:ABD5`, `83:AC62` |
| Controller direct page | +$27 | 1 | Own health starts at two. The body test checks this byte separately from the masked parent health check. | `83:ABBB`, `84:9B05`, `84:9B07` |
| Controller direct page | +$28 | 1 | Cleared on initialization. No local read in the two flight states. | `83:AB79` |
| Controller direct page | +$37 | 1 | Heading index zero through 31, initially aimed at the player. Return steering advances one bin, holds or retreats one bin. Bit four of the difference resolves an exact opposite heading by decrement. | `83:AB7F`, `83:AC02`, `83:AC06`, `83:AC0A`, `83:AC0E`, `83:AC12`, `83:AC14` |
| Controller direct page | +$38 | 1 | Straight-flight countdown seeded with $28. Decrement follows movement. The first steering call can occur only after forty such visits. There is no local timeout during steering. | `83:AB9B`, `83:ABC9`, `83:ABCB`, `83:ABCF` |
| Boomer Kuwanger direct page | +$03 | 1 | Throw substate zero starts the script, two waits for a marker, and four counts the recovery period. | `87:8DE6`, `87:8DE8`, `87:8DFC`, `87:8E41`, `87:8E55` |
| Boomer Kuwanger direct page | +$0F | 1 | Low seven bits of a fresh parent record enable a spawn attempt. The separate high bit selects recovery even if allocation fails. | `87:8E0F`, `87:8E11`, `87:8E13`, `87:8E3B`, `87:8E3D` |
| Boomer Kuwanger direct page | +$17 | 1 | The script loader sets the high freshness bit. The producer consumes it before requesting a slot. No immediate retry on the same consumed marker. | `84:8F49`, `84:8F4D`, `87:8E07`, `87:8E09`, `87:8E0D` |
| Boomer Kuwanger direct page | +$27 | 1 | Only the low seven bits of the linked parent health are tested by the projectile. A hit marker alone does not keep the projectile active. | `83:AB58`, `83:AB5A`, `83:AB5C`, `83:AB60` |
| Boomer Kuwanger direct page | +$34 | 1 | Recovery timer of eight eligible parent visits after the script end flag. | `87:8E4A`, `87:8E51`, `87:8E53` |
| Absolute low WRAM | $0000 | 8 | Temporary integer source X, source Y, target X and target Y. The initial direction uses the current player. Steering explicitly supplies a point above the parent. The integrator can later reuse byte zero. | `84:A081`, `84:A086`, `84:A08C`, `84:A092`, `83:ABE4`, `83:ABEE`, `83:ABF3`, `83:ABF8`, `82:822B` |
| Absolute low WRAM | $0008 | 6 | After D is temporarily set to zero, the direction code uses three words for magnitudes and ratio testing. These are not projectile +$08 through +$0D. | `84:A0A0`, `84:A0A8`, `84:A0BD`, `84:A0E6`, `84:A0EB`, `84:A100` |
| Data bank $86 | $BB5A | 64 | Eight groups of eight bytes. Horizontal sign adds $20, vertical sign $10 and horizontal dominance eight. The bounded ratio loop selects an additional zero through four. | `84:A0B4`, `84:A0C9`, `84:A0DD`, `84:A0ED`, `84:A0FC`, `84:A103` |
| Data bank $86 | $EE37 | 128 | Thirty-two signed velocity pairs with four-byte stride. Heading zero is up, eight right, sixteen down and twenty-four left. A cardinal step spans four pixels after doubling. | `83:AB81`, `83:AB86`, `83:AB8C`, `83:AC16`, `83:AC1B`, `83:AC21` |
| Boomer Kuwanger direct page | +$35 | 1 | Incremented only on a successful allocation. A nonzero value shifts script-selection indices by seven until the post-action catch check clears this byte. | `87:8E1B`, `87:90B1`, `87:90B6`, `87:8C29` |
| Boomer Kuwanger direct page | +$37 | 1 | A return increments this byte after both distance checks. A nonzero value is consumed after the parent combat action. This is not the projectile heading at the same offset. | `83:AC55`, `87:8C23`, `87:8C27` |
| Boomer Kuwanger direct page | +$13 | 1 | The combat wrapper preserves this timer around the script reset after a return. | `87:8C2B`, `87:8C32`, `87:8C37` |
| Data bank $86 | $C597 | 12 | Parent selector bytes. Throw startup index five selects $15. Recovery index zero selects $19 if the horn is away and zero on failure with no prior outstanding horn. | `87:8DF5`, `87:8E43`, `87:90B6`, `87:90B9` |
| Absolute low WRAM | $1F14 | 1 | Selects normal or combined restricted hostile traversal. The main actor selector $1F15 is sampled later. | `80:D24D`, `80:D252`, `80:D257`, `80:D267` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F7C9` | `7B F8` | `80` | `80:F87B` | `80:D4FD` | Bank $80 word table $F793 plus $36 from twice ID $1B selects the bridge. |
| `80:F87C` | `58 AB 83` | encoded | `83:AB58` | `80:F87B` | Three operand bytes supply the complete controller address, low byte through program bank. |
| `83:AB73` | `79 AB` | `83` | `83:AB79` | `83:AB70` | Even offset $00 selects one-time setup. |
| `83:AB75` | `C5 AB` | `83` | `83:ABC5` | `83:AB70` | Even offset $02 selects fixed outbound velocity. |
| `83:AB77` | `DD AB` | `83` | `83:ABDD` | `83:AB70` | Even offset $04 selects steered return. |
| `83:AB93` | `19 C3` | `86` | `86:C319` | `83:AB92` | The immediate offset $C319 is stored in +$20 for the common data bank $86. |
| `87:8DEB` | `F1 8D` | `87` | `87:8DF1` | `87:8DE8` | Even offset $00 selects launch preparation. |
| `87:8DED` | `FF 8D` | `87` | `87:8DFF` | `87:8DE8` | Even offset $02 selects marker-triggered allocation. |
| `87:8DEF` | `4D 8E` | `87` | `87:8E4D` | `87:8DE8` | Even offset $04 selects eight-visit recovery. |
| `80:F8FD` | `E0 F9` | `80` | `80:F9E0` | `80:D55A` | Parent ID five resolves through a different directory from the hostile ID. |
| `87:8A83` | `8B 8A` | `87` | `87:8A8B` | `87:8A80` | Even offset $00 selects initialization. |
| `87:8A85` | `D2 8A` | `87` | `87:8AD2` | `87:8A80` | Even offset $02 selects appearance. |
| `87:8A87` | `1A 8C` | `87` | `87:8C1A` | `87:8A80` | Even offset $04 selects combat. |
| `87:8A89` | `7E 90` | `87` | `87:907E` | `87:8A80` | Even offset $06 selects retirement. |
| `87:8CF2` | `FC 8C` | `87` | `87:8CFC` | `87:8C20` | Even offset $00 selects dash. |
| `87:8CF4` | `E6 8D` | `87` | `87:8DE6` | `87:8C20` | Even offset $02 selects horn throw. |
| `87:8CF6` | `5A 8E` | `87` | `87:8E5A` | `87:8C20` | Even offset $04 selects warp. |
| `87:8CF8` | `46 8F` | `87` | `87:8F46` | `87:8C20` | Even offset $06 selects grab. |
| `87:8CFA` | `F4 8F` | `87` | `87:8FF4` | `87:8C20` | Even offset $08 selects recoil. |
| `82:80EA` | `0B 81` | `82` | `82:810B` | `82:80E7` | Even offset $00 selects queue zero. |
| `82:80EC` | `20 81` | `82` | `82:8120` | `82:80E7` | Even offset $02 selects queue two. |
| `82:80EE` | `35 81` | `82` | `82:8135` | `82:80E7` | Even offset $04 selects queue four. |
| `82:80F0` | `4A 81` | `82` | `82:814A` | `82:80E7` | Even offset $06 selects queue six. |
| `82:80F2` | `5F 81` | `82` | `82:815F` | `82:80E7` | Even offset $08 selects queue eight. |
| `82:80F4` | `F6 80` | `82` | `82:80F6` | `82:80E7` | Even offset $0A selects queue ten. |
| `80:D4B0` | `E9 D4` | `80` | `80:D4E9` | `80:D4AF` | Call the snapshot entry while retaining the bank-local return frame. |
| `80:D4CF` | `F3 D4` | `80` | `80:D4F3` | `80:D4CE` | Negative records enter the same ID table without taking a position snapshot. |
| `80:D4D8` | `B4 80 82` | encoded | `82:80B4` | `80:D4D7` | Retest display eligibility without advancing this controller. |
| `83:AB61` | `A3 83 82` | encoded | `82:83A3` | `83:AB60` | Otherwise clear the projectile without incrementing the parent return byte. |
| `83:AB6B` | `A2 88 80` | encoded | `80:88A2` | `83:AB6A` | Issue control request $51 before selecting the state. |
| `83:AB7C` | `7C A0 84` | encoded | `84:A07C` | `83:AB7B` | Obtain the initial direction index. |
| `83:ABB0` | `07 8F 84` | encoded | `84:8F07` | `83:ABAF` | Install script $16 immediately. |
| `83:ABBE` | `03 9B 84` | encoded | `84:9B03` | `83:ABBD` | Invoke the common contact routine before any position step. |
| `83:ABC2` | `B4 80 82` | encoded | `82:80B4` | `83:ABC1` | Tail-call the display gate. |
| `83:ABC6` | `0A 82 82` | encoded | `82:820A` | `83:ABC5` | Integrate the current velocity before decrementing the timer. |
| `83:ABD2` | `EA 8E 84` | encoded | `84:8EEA` | `83:ABD1` | Advance the script on either path. |
| `83:ABD6` | `03 9B 84` | encoded | `84:9B03` | `83:ABD5` | Test contact after movement. |
| `83:ABDA` | `B4 80 82` | encoded | `82:80B4` | `83:ABD9` | Request display even on the transition visit. |
| `83:ABFE` | `97 A0 84` | encoded | `84:A097` | `83:ABFD` | Quantize the displacement in absolute scratch. |
| `83:AC28` | `0A 82 82` | encoded | `82:820A` | `83:AC27` | Integrate the new vector immediately. |
| `83:AC59` | `A3 83 82` | encoded | `82:83A3` | `83:AC58` | Retire immediately without the miss-path script, contact or display calls. |
| `83:AC5F` | `EA 8E 84` | encoded | `84:8EEA` | `83:AC5E` | Advance the script. |
| `83:AC63` | `03 9B 84` | encoded | `84:9B03` | `83:AC62` | Run the contact test. |
| `83:AC67` | `B4 80 82` | encoded | `82:80B4` | `83:AC66` | Submit through the standard display gate. |
| `87:8DF2` | `9B AC 84` | encoded | `84:AC9B` | `87:8DF1` | Run the parent orientation helper. |
| `87:8DF8` | `B1 90` | `87` | `87:90B1` | `87:8DF7` | Request selector five from the parent script helper. |
| `87:8E00` | `9B AC 84` | encoded | `84:AC9B` | `87:8DFF` | Run the orientation helper. |
| `87:8E04` | `EA 8E 84` | encoded | `84:8EEA` | `87:8E03` | Advance the parent script first. |
| `87:8E16` | `58 83 82` | encoded | `82:8358` | `87:8E15` | Search the hostile pool. Success and failure both return with full X. |
| `87:8E46` | `B1 90` | `87` | `87:90B1` | `87:8E45` | Install parent selector zero. |
| `87:8E4E` | `EA 8E 84` | encoded | `84:8EEA` | `87:8E4D` | Advance the parent script. |
| `84:9B20` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B1F` | Test overlap. |
| `84:9B26` | `07 9D` | `84` | `84:9D07` | `84:9B25` | Continue the player response. |
| `80:F9E1` | `7E 8A 87` | encoded | `87:8A7E` | `80:F9E0` | Enter the linked parent in bank $87. |
| `87:8C33` | `07 8F 84` | encoded | `84:8F07` | `87:8C32` | Install the parent script. |
| `87:90BD` | `07 8F 84` | encoded | `84:8F07` | `87:90BC` | Install it through the shared routine. |
| `84:9B36` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B35` | Test the vehicle instead. |
| `84:9B3C` | `7E 9D` | `84` | `84:9D7E` | `84:9B3B` | Enter the vehicle response. |
| `80:D253` | `C0 D4` | `80` | `80:D4C0` | `80:D252` | Nonzero runs the combined restricted sweep. |
| `80:D258` | `A3 D4` | `80` | `80:D4A3` | `80:D257` | Run the hostile pool. |
| `80:D260` | `16 D3` | `80` | `80:D316` | `80:D25F` | Restricted intervening pass. |
| `80:D265` | `F4 D2` | `80` | `80:D2F4` | `80:D264` | Ordinary intervening pass. |
| `80:D26D` | `1D D5` | `80` | `80:D51D` | `80:D26C` | Run restricted actors. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Dispatch main actors, including the body. |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Enter the regular snapshot and dispatch path. |
| `87:8BFD` | `FE 9F 84` | encoded | `84:9FFE` | `87:8BFC` | Call the setup service. |
| `87:8C16` | `A2 87 80` | encoded | `80:87A2` | `87:8C15` | Issue the gated control request. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D4A3

Normal hostile traversal starts at the first of eight records.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428        ; Load the base $1428.
80:D4A8  16   8   TCD
80:D4A9  16   8   SEP #$30          ; Normalize A and indices to byte width for each slot.
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2      ; Zero status skips the record.
80:D4AF   8   8   JSR $D4E9         ; Call the snapshot entry while retaining the bank-local return frame.
80:D4B2   8   8   REP #$21          ; Clear carry and use a word accumulator.
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040        ; Advance by the $40-byte record size.
80:D4B8  16   8   CMP #$1628
80:D4BB  16   8   BCC $80:D4A8      ; Continue below $1628.
80:D4BD  16   8   SEP #$30
80:D4BF   8   8   RTS
```

### 80:D4C0

The combined restricted traversal begins eight records earlier.

```asm
; Source    M   X   Instruction       Interpretation
80:D4C0   8   8   REP #$20
80:D4C2  16   8   LDA #$1228        ; This pass covers $1228 through $1627.
80:D4C5  16   8   TCD
80:D4C6  16   8   SEP #$30          ; Restore byte registers.
80:D4C8   8   8   LDA $00
80:D4CA   8   8   BEQ $80:D4DB      ; Skip empty slots.
80:D4CC   8   8   BPL $80:D4D3      ; Nonnegative occupied status branches to presentation only.
80:D4CE   8   8   JSR $D4F3         ; Negative records enter the same ID table without taking a position snapshot.
80:D4D1   8   8   BRA $80:D4DB      ; Continue the traversal.
```

### 80:D4D3

Held positive records require a prior admission marker.

```asm
; Source    M   X   Instruction       Interpretation
80:D4D3   8   8   LDA $0E
80:D4D5   8   8   BPL $80:D4DB      ; Skip if bit seven is clear.
80:D4D7   8   8   JSL $8280B4       ; Retest display eligibility without advancing this controller.
80:D4DB   8   8   REP #$21
80:D4DD  16   8   TDC
80:D4DE  16   8   ADC #$0040        ; Advance by the same record stride.
80:D4E1  16   8   CMP #$1628
80:D4E4  16   8   BCC $80:D4C5      ; Stop at the common exclusive limit.
80:D4E6  16   8   SEP #$30
80:D4E8   8   8   RTS
```

### 80:D4E9

Snapshot integer coordinates and select a hostile controller.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22           ; Save integer X to +$22.
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24           ; Save integer Y to +$24.
80:D4F3  16   8   SEP #$20          ; Restricted negative records join here.
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Clear the prior high admission bit only.
80:D4F9   8   8   LDA $0A           ; Read the ID from this record.
80:D4FB   8   8   ASL A             ; Double it for a word offset.
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Jump through the bank $80 table. The bridge RTS will return to the traversal.
```

### 80:F87B

Long call with a local return to the pool traversal.

```asm
; Source    M   X   Instruction       Interpretation
80:F87B   8   8   JSL $83AB58       ; The 24-bit target includes bank $83 and receives D at the current record.
80:F87F   8   8   RTS               ; After RTL, unwind the bank-local caller with RTS.
```

### 83:AB58

Before every state, check the linked record health.

```asm
; Source    M   X   Instruction       Interpretation
83:AB58   8   8   LDY #$27          ; Y selects the linked +$27 byte.
83:AB5A   8   8   LDA ($0C),Y       ; The indirect word at +$0C is a live parent slot address, read through the data bank.
83:AB5C   8   8   AND #$7F          ; Ignore the high hit marker.
83:AB5E   8   8   BNE $83:AB64      ; Nonzero low health permits this visit.
83:AB60   8   8   JML $8283A3       ; Otherwise clear the projectile without incrementing the parent return byte.
```

### 83:AB64

Handle a script flag and dispatch on the raw state offset.

```asm
; Source    M   X   Instruction       Interpretation
83:AB64   8   8   LDA $0F           ; Read the projectile script flags before the state body.
83:AB66   8   8   BPL $83:AB6E      ; A clear high bit skips the request.
83:AB68   8   8   LDA #$51
83:AB6A   8   8   JSL $8088A2       ; Issue control request $51 before selecting the state.
83:AB6E   8   8   LDX $01           ; Load the byte state without rescaling.
83:AB70   8   8   JMP ($AB73,X)     ; Three words select setup, outbound movement or return steering.
```

### 83:AB79

Set a heading, collision properties and the outward timer.

```asm
; Source    M   X   Instruction       Interpretation
83:AB79   8   8   STZ $28           ; Clear +$28.
83:AB7B   8   8   JSL $84A07C       ; Obtain the initial direction index.
83:AB7F   8   8   STA $37           ; Preserve the index for later steering.
83:AB81   8   8   ASL A             ; Two shifts scale the index into pairs of signed words.
83:AB82   8   8   ASL A
83:AB83   8   8   TAX
83:AB84   8   8   REP #$20
83:AB86  16   8   LDA $EE37,X       ; Read horizontal velocity from the normal data bank.
83:AB89  16   8   ASL A             ; Double the word before storing.
83:AB8A  16   8   STA $1A
83:AB8C  16   8   LDA $EE39,X       ; Read upward speed from the second word of the same pair.
83:AB8F  16   8   ASL A
83:AB90  16   8   STA $1C           ; Store twice this component.
83:AB92  16   8   LDA #$C319
83:AB95  16   8   STA $20           ; Install the bank-relative contact offset.
83:AB97  16   8   SEP #$20
83:AB99   8   8   LDA #$28
83:AB9B   8   8   STA $38           ; Start a 40-visit countdown.
83:AB9D   8   8   LDA $7F8269
83:ABA1   8   8   STA $18           ; Copy a runtime resource byte.
83:ABA3   8   8   LDA $7F8369
83:ABA7   8   8   STA $11           ; Copy the corresponding attribute byte.
83:ABA9   8   8   LDA #$75
83:ABAB   8   8   STA $16           ; Use group $75.
83:ABAD   8   8   LDA #$16
83:ABAF   8   8   JSL $848F07       ; Install script $16 immediately.
83:ABB3   8   8   LDA #$02
83:ABB5   8   8   STA $01           ; Request state two for the next eligible visit.
83:ABB7   8   8   LDA #$02
83:ABB9   8   8   STA $26           ; Initialize +$26 and +$27 to two.
83:ABBB   8   8   STA $27
83:ABBD   8   8   JSL $849B03       ; Invoke the common contact routine before any position step.
83:ABC1   8   8   JML $8280B4       ; Tail-call the display gate.
```

### 83:ABC5

Move straight for forty visits, including the expiration visit.

```asm
; Source    M   X   Instruction       Interpretation
83:ABC5   8   8   JSL $82820A       ; Integrate the current velocity before decrementing the timer.
83:ABC9   8   8   DEC $38           ; Decrement the byte in +$38.
83:ABCB   8   8   BNE $83:ABD1      ; Any nonzero value keeps state two.
83:ABCD   8   8   LDA #$04
83:ABCF   8   8   STA $01           ; Expiration selects four but does not run steering on this visit.
83:ABD1   8   8   JSL $848EEA       ; Advance the script on either path.
83:ABD5   8   8   JSL $849B03       ; Test contact after movement.
83:ABD9   8   8   JML $8280B4       ; Request display even on the transition visit.
```

### 83:ABDD

Form a target 16 pixels above the linked record and choose one turn step.

```asm
; Source    M   X   Instruction       Interpretation
83:ABDD   8   8   REP #$30          ; Widen A and indices for addresses and coordinates.
83:ABDF  16  16   LDX $0C           ; Reload the live parent word.
83:ABE1  16  16   LDA $0005,X
83:ABE4  16  16   STA $0004         ; Destination X is the parent integer X.
83:ABE7  16  16   LDA $0008,X
83:ABEA  16  16   SEC
83:ABEB  16  16   SBC #$0010        ; Shift the target above the parent by sixteen pixels.
83:ABEE  16  16   STA $0006         ; Write target Y.
83:ABF1  16  16   LDA $05
83:ABF3  16  16   STA $0000         ; Write current integer X.
83:ABF6  16  16   LDA $08
83:ABF8  16  16   STA $0002         ; Write current integer Y.
83:ABFB  16  16   SEP #$30          ; The direction helper takes byte registers.
83:ABFD   8   8   JSL $84A097       ; Quantize the displacement in absolute scratch.
83:AC01   8   8   SEC
83:AC02   8   8   SBC $37           ; Subtract the saved direction from the requested direction.
83:AC04   8   8   BEQ $83:AC10      ; Equality makes no turn.
83:AC06   8   8   AND #$10          ; Inspect bit four of the byte difference.
83:AC08   8   8   BEQ $83:AC0E      ; Clear bit means increment.
83:AC0A   8   8   DEC $37           ; Decrement for a set bit, including a separation of sixteen headings.
83:AC0C   8   8   BRA $83:AC10      ; Join the masking step.
```

### 83:AC0E

Wrap to 32 headings, double both components and move before testing arrival.

```asm
; Source    M   X   Instruction       Interpretation
83:AC0E   8   8   INC $37           ; Advance by one index on the positive side.
83:AC10   8   8   LDA $37
83:AC12   8   8   AND #$1F          ; Mask to the low five bits on every path.
83:AC14   8   8   STA $37           ; Store the wrapped heading.
83:AC16   8   8   ASL A             ; Two shifts select a four-byte pair.
83:AC17   8   8   ASL A
83:AC18   8   8   TAX
83:AC19   8   8   REP #$30          ; Widen both A and X before the movement call.
83:AC1B  16  16   LDA $EE37,X       ; Read the first component.
83:AC1E  16  16   ASL A
83:AC1F  16  16   STA $1A           ; Write the doubled horizontal speed.
83:AC21  16  16   LDA $EE39,X       ; Read the second component.
83:AC24  16  16   ASL A
83:AC25  16  16   STA $1C           ; Write the doubled upward speed.
83:AC27  16  16   JSL $82820A       ; Integrate the new vector immediately.
```

### 83:AC2B

Accept arrival only within five integer pixels on both axes.

```asm
; Source    M   X   Instruction       Interpretation
83:AC2B  16  16   LDX $0C           ; Reload the parent address with word indices after integration.
83:AC2D  16  16   LDA $05
83:AC2F  16  16   SEC
83:AC30  16  16   SBC $0005,X       ; Subtract parent integer X from new projectile X.
83:AC33  16  16   BCS $83:AC39      ; Nonnegative unsigned subtraction skips the two-byte negation.
83:AC35  16  16   EOR #$FFFF
83:AC38  16  16   INC A
83:AC39  16  16   CMP #$0006        ; Compare absolute X difference against six.
83:AC3C  16  16   BCS $83:AC5C      ; Six or more misses, so no Y test is needed.
83:AC3E  16  16   LDA $08
83:AC40  16  16   CLC
83:AC41  16  16   ADC #$0010        ; Add sixteen to projectile Y to compare against the same target.
83:AC44  16  16   SEC
83:AC45  16  16   SBC $0008,X       ; Subtract the parent Y.
83:AC48  16  16   BCS $83:AC4E      ; No borrow skips correction.
83:AC4A  16  16   EOR #$FFFF
83:AC4D  16  16   INC A
83:AC4E  16  16   CMP #$0006        ; Test the second absolute difference against six.
83:AC51  16  16   BCS $83:AC5C      ; Six or more follows the normal active tail.
83:AC53  16  16   SEP #$20          ; Restore byte A but retain the full parent pointer in X.
83:AC55   8  16   INC $0037,X       ; Increment one byte in the parent at +$37.
83:AC58   8  16   JML $8283A3       ; Retire immediately without the miss-path script, contact or display calls.
```

### 83:AC5C

A miss retains state four.

```asm
; Source    M   X   Instruction       Interpretation
83:AC5C  16  16   SEP #$30          ; Restore byte registers on either axis miss.
83:AC5E   8   8   JSL $848EEA       ; Advance the script.
83:AC62   8   8   JSL $849B03       ; Run the contact test.
83:AC66   8   8   JML $8280B4       ; Submit through the standard display gate.
```

### 82:83A3

Clear status and flags without erasing the whole projectile.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Zero the leading status and primary state together.
82:83A7  16   8   STZ $02           ; Clear both subordinate state bytes.
82:83A9  16   8   STZ $0E           ; Clear admission and script flags.
82:83AB  16   8   STZ $2C           ; Clear the +$2C pair.
82:83AD  16   8   SEP #$20          ; Restore byte A. The early parent-health exit uses byte indices, while successful return enters with word X.
82:83AF   8   8   RTL
```

### 84:A07C

Player-aim entry builds the absolute temporary coordinate pairs.

```asm
; Source    M   X   Instruction       Interpretation
84:A07C   8   8   PHP               ; Preserve processor widths and flags.
84:A07D   8   8   REP #$20
84:A07F  16   8   LDA $05
84:A081  16   8   STA $0000         ; Store source integer X.
84:A084  16   8   LDA $08
84:A086  16   8   STA $0002         ; Store source integer Y.
84:A089  16   8   LDA $0BAD         ; Read player X at $0BAD.
84:A08C  16   8   STA $0004         ; Write target X.
84:A08F  16   8   LDA $0BB0         ; Read player Y at $0BB0.
84:A092  16   8   STA $0006         ; Write target Y.
84:A095  16   8   BRA $84:A09A      ; Join the common quantizer after a single PHP.
```

### 84:A097

Return-aim entry keeps the points already supplied.

```asm
; Source    M   X   Instruction       Interpretation
84:A097   8   8   PHP               ; Save the caller status without rereading player position.
84:A098   8   8   REP #$20          ; Use word A for coordinate differences.
```

### 84:A09A

Build an index from signs and dominant axis.

```asm
; Source    M   X   Instruction       Interpretation
84:A09A  16   8   SEP #$10          ; Byte X tracks sign and ratio class.
84:A09C  16   8   PHD               ; Save the projectile direct page.
84:A09D  16   8   LDA #$0000
84:A0A0  16   8   TCD               ; Set D to zero temporarily.
84:A0A1  16   8   LDX #$00
84:A0A3  16   8   LDA $04
84:A0A5  16   8   SEC
84:A0A6  16   8   SBC $00           ; Compute target X minus source X.
84:A0A8  16   8   STA $08
84:A0AA  16   8   BPL $84:A0B8      ; A nonnegative result needs no sign bit.
84:A0AC  16   8   EOR #$FFFF
84:A0AF  16   8   INC A
84:A0B0  16   8   STA $08           ; Save horizontal magnitude for a negative result.
84:A0B2  16   8   TXA
84:A0B3  16   8   CLC
84:A0B4  16   8   ADC #$0020        ; Add $20 for a leftward vector.
84:A0B7  16   8   TAX
84:A0B8  16   8   LDA $02
84:A0BA  16   8   SEC
84:A0BB  16   8   SBC $06           ; Compute source Y minus target Y, positive upward.
84:A0BD  16   8   STA $0A
84:A0BF  16   8   BPL $84:A0CD      ; A nonnegative value skips the correction.
84:A0C1  16   8   EOR #$FFFF
84:A0C4  16   8   INC A
84:A0C5  16   8   STA $0A           ; Save the vertical magnitude after negation.
84:A0C7  16   8   TXA
84:A0C8  16   8   CLC
84:A0C9  16   8   ADC #$0010        ; Add $10 for downward movement.
84:A0CC  16   8   TAX
84:A0CD  16   8   LDA $0A
84:A0CF  16   8   CMP $08
84:A0D1  16   8   BCS $84:A0E1      ; Keep the magnitudes in place for vertical dominance, including equality.
84:A0D3  16   8   PHA
84:A0D4  16   8   LDA $08
84:A0D6  16   8   STA $0A           ; Otherwise move the larger horizontal magnitude to $0A.
84:A0D8  16   8   PLA
84:A0D9  16   8   STA $08           ; Save the smaller magnitude in $08.
84:A0DB  16   8   TXA
84:A0DC  16   8   CLC
84:A0DD  16   8   ADC #$0008        ; Add eight for horizontal dominance.
84:A0E0  16   8   TAX
```

### 84:A0E1

Classify the magnitude ratio without division.

```asm
; Source    M   X   Instruction       Interpretation
84:A0E1  16   8   LDA $08
84:A0E3  16   8   ASL A             ; Shift the smaller magnitude three times.
84:A0E4  16   8   ASL A
84:A0E5  16   8   ASL A
84:A0E6  16   8   STA $08           ; Store eight times the smaller magnitude, modulo 65536.
84:A0E8  16   8   LDA $0A
84:A0EA  16   8   ASL A
84:A0EB  16   8   STA $0C           ; Store twice the larger magnitude.
84:A0ED  16   8   LDY #$04          ; Permit at most four increments of the lookup index.
84:A0EF  16   8   LDA $0A
84:A0F1  16   8   CMP $08           ; Compare the current odd multiple of the larger magnitude with eight times the smaller.
84:A0F3  16   8   BCS $84:A100      ; Equality keeps the lower bin.
84:A0F5  16   8   LDA $0A
84:A0F7  16   8   CLC
84:A0F8  16   8   ADC $0C           ; Add two more copies of the larger value on each failed comparison.
84:A0FA  16   8   STA $0A
84:A0FC  16   8   INX               ; Advance the ratio bin.
84:A0FD  16   8   DEY
84:A0FE  16   8   BNE $84:A0EF      ; Repeat for multipliers one, three, five and seven.
84:A100  16   8   PLD               ; Restore projectile D.
84:A101  16   8   SEP #$20
84:A103   8   8   LDA $BB5A,X       ; Read the heading byte in the normal data bank. Only five entries in each eight-byte group are indexed.
84:A106   8   8   PLP               ; Restore the saved processor flags.
```

### 84:A107

Return a heading in the low byte of A.

```asm
; Source    M   X   Instruction       Interpretation
84:A107   8   8   RTL               ; Both callers use byte A and indices. The caller supplies SEC before computing a turn.
```

### 82:820A

Position integration preserves the calling widths.

```asm
; Source    M   X   Instruction       Interpretation
82:820A   8   8   PHP               ; The straight visit enters with byte registers. The return visit enters with both registers wide.
82:820B   8   8   REP #$21          ; Widen A and clear carry.
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add signed horizontal velocity to the low position word.
82:8211  16   8   STA $04           ; Store the fractional and low integer bytes.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C      ; Select zero or $FF for the speed sign extension.
82:821B   8   8   DEC A
82:821C   8   8   ADC $06           ; Propagate the low carry to the high integer byte.
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract signed upward velocity from the low Y word.
82:8227  16   8   STA $07           ; Store the Y fraction and low integer byte.
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000         ; Reuse absolute scratch, no longer needed by the heading helper.
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000         ; Negative velocity uses $FF as the high subtraction byte.
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Carry the low borrow into the final Y subtraction.
82:823A   8   8   STA $09
82:823C   8   8   PLP               ; PLP restores byte widths for state two or word widths for state four.
```

### 82:823D

Return to the motion caller.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Shown for the byte-width straight path. The same RTL also serves the word-width return path.
```

### 82:8358

Search for a free hostile record from the bottom of the pool.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8   8   REP #$30          ; Force word registers.
82:835A  16  16   LDX #$1428        ; First record at $1428.
82:835D  16  16   LDA $0000,X       ; Status and primary state together must be zero.
82:8360  16  16   BEQ $82:833B      ; Successful search jumps to the shared return.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040        ; Add one $40-byte stride.
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628
82:836B  16  16   BCC $82:835D      ; Repeat below $1628.
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01          ; Exhaustion returns A equal to one, Z clear and indices still wide.
82:8371   8  16   RTL
```

### 82:833B

Return the free slot in full-width X.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z explicitly, leaving word indices.
82:833D   8  16   RTL
```

### 87:8DE6

Resolve the launching action substate in the linked parent.

```asm
; Source    M   X   Instruction       Interpretation
87:8DE6   8   8   LDX $03           ; The parent uses its own +$03 byte.
87:8DE8   8   8   JMP ($8DEB,X)     ; Dispatch through three word offsets in bank $87.
```

### 87:8DF1

Prepare the launch script.

```asm
; Source    M   X   Instruction       Interpretation
87:8DF1   8   8   JSL $84AC9B       ; Run the parent orientation helper.
87:8DF5   8   8   LDA #$05
87:8DF7   8   8   JSR $90B1         ; Request selector five from the parent script helper.
87:8DFA   8   8   LDA #$02
87:8DFC   8   8   STA $03           ; Advance the launch substate to two.
87:8DFE   8   8   RTS
```

### 87:8DFF

Only a fresh marker with nonzero low flags permits allocation.

```asm
; Source    M   X   Instruction       Interpretation
87:8DFF   8   8   JSL $84AC9B       ; Run the orientation helper.
87:8E03   8   8   JSL $848EEA       ; Advance the parent script first.
87:8E07   8   8   LDA $17
87:8E09   8   8   BPL $87:8E4C      ; Require the high bit of +$17 or return.
87:8E0B   8   8   AND #$7F
87:8E0D   8   8   STA $17           ; Consume that marker before any allocation attempt.
87:8E0F   8   8   LDA $0F
87:8E11   8   8   AND #$7F          ; Keep the low seven bits of the parent script flags.
87:8E13   8   8   BEQ $87:8E3B      ; Zero bypasses creation and goes to the end-flag check.
87:8E15   8   8   JSL $828358       ; Search the hostile pool. Success and failure both return with full X.
```

### 87:8E19

Successful launch copies integer coordinates and installs a parent pointer.

```asm
; Source    M   X   Instruction       Interpretation
87:8E19   8  16   BNE $87:8E39      ; Exhaustion skips all counters and child stores.
87:8E1B   8  16   INC $35           ; Count only successful launches in parent +$35.
87:8E1D   8  16   INC $0000,X       ; Activate the free record with status one.
87:8E20   8  16   LDA #$1B
87:8E22   8  16   STA $000A,X       ; Install hostile ID $1B.
87:8E25   8  16   REP #$20
87:8E27  16  16   LDA $05
87:8E29  16  16   STA $0005,X       ; Copy parent integer X.
87:8E2C  16  16   LDA $08
87:8E2E  16  16   SEC
87:8E2F  16  16   SBC #$0018        ; Subtract 24 from parent Y for the starting point.
87:8E32  16  16   STA $0008,X       ; Store integer Y without touching its fraction.
87:8E35  16  16   TDC               ; TDC obtains the parent record base.
87:8E36  16  16   STA $000C,X       ; Install the word pointer at projectile +$0C.
87:8E39  16  16   SEP #$30          ; Normalize register widths on both paths.
```

### 87:8E3B

Handle the high end flag independently of allocation.

```asm
; Source    M   X   Instruction       Interpretation
87:8E3B   8   8   LDA $0F
87:8E3D   8   8   BPL $87:8E4C      ; A clear high flag keeps the launching substate.
87:8E3F   8   8   LDA #$04
87:8E41   8   8   STA $03           ; Select recovery even when the allocator was full.
87:8E43   8   8   LDA #$00
87:8E45   8   8   JSR $90B1         ; Install parent selector zero.
87:8E48   8   8   LDA #$08
87:8E4A   8   8   STA $34           ; Set a countdown of eight calls.
87:8E4C   8   8   RTS
```

### 87:8E4D

Recover from the launching action.

```asm
; Source    M   X   Instruction       Interpretation
87:8E4D   8   8   JSL $848EEA       ; Advance the parent script.
87:8E51   8   8   DEC $34           ; Decrement once per recovery visit.
87:8E53   8   8   BNE $87:8E59      ; Return until expiration.
87:8E55   8   8   STZ $03           ; Reset both substate and action offset to zero.
87:8E57   8   8   STZ $02
87:8E59   8   8   RTS
```

### 84:8EEA

Shared script tick and relative transition.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP               ; Preserve caller status and data bank.
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30
84:8EEE   8   8   DEC $13           ; Decrement the script timer.
84:8EF0   8   8   BNE $84:8F4F      ; Keep the current record on a nonzero result.
84:8EF2   8   8   LDA #$AF
84:8EF4   8   8   PHA
84:8EF5   8   8   PLB               ; Use the script bank for expiration.
84:8EF6   8   8   REP #$21
84:8EF8  16   8   LDA $14
84:8EFA  16   8   ADC #$0003        ; Advance the record pointer by three.
84:8EFD  16   8   LDY $0F
84:8EFF  16   8   BPL $84:8F38      ; Without a high flag install the sequential record.
84:8F01  16   8   STA $14
84:8F03  16   8   ADC ($14)         ; On a high flag add the indirect displacement.
84:8F05  16   8   BRA $84:8F38      ; Join the record installer.
```

### 84:8F07

Script installation sets the freshness flag consumed by the launch routine.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP
84:8F08   8   8   PHB
84:8F09   8   8   REP #$30
84:8F0B  16  16   STA $000E         ; Save the selector in absolute scratch.
84:8F0E  16  16   LDA $16
84:8F10  16  16   AND #$00FF
84:8F13  16  16   STA $000C         ; Isolate the group ID.
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C         ; Form three times the group.
84:8F1B  16  16   TAX
84:8F1C  16  16   LDA $AFA000,X
84:8F20  16  16   STA $14           ; Save the bank-local base.
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X
84:8F28   8  16   PHA
84:8F29   8  16   PLB               ; Switch to the group bank.
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF
84:8F32  16  16   ASL A             ; Scale the selector to word offsets.
84:8F33  16  16   TAY
84:8F34  16  16   LDA ($14),Y       ; Load the relative word.
84:8F36  16  16   ADC $14
84:8F38  16  16   STA $14           ; Install the selected record offset.
84:8F3A  16  16   SEP #$30
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Load its duration.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Copy its flag byte.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17           ; Install the third byte.
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17           ; Set bit seven even before the next tick.
84:8F4F   8   8   PLB               ; Restore the data bank.
84:8F50   8   8   PLP               ; Restore the caller flags.
```

### 84:8F51

Return after script service.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; Both callers here use byte registers.
```

### 82:80B4

Offscreen rejection does not release the slot.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D         ; Compute X relative to the camera.
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Reject outside the unsigned window after adding 32.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50         ; Compute Y relative to the camera.
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Accept Y when the biased value is below $0100.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Clear only the presentation marker on rejection.
82:80D8   8   8   RTL
```

### 82:80D9

Mark admission before queue selection.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Write $81 before queue processing.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12           ; Load the local queue offset. The horn initializer does not explicitly write it.
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A          ; A negative value selects offset ten.
82:80E7   8   8   JMP ($80EA,X)     ; Jump through the queue word table.
```

### 84:9B03

Contact checks run before the new display call.

```asm
; Source    M   X   Instruction       Interpretation
84:9B03   8   8   REP #$10
84:9B05   8  16   LDA $27           ; Read the full projectile health byte.
84:9B07   8  16   BEQ $84:9B79      ; Zero prevents contact.
84:9B09   8  16   LDA $0E
84:9B0B   8  16   BEQ $84:9B3E      ; Require a nonzero admission marker.
84:9B0D   8  16   LDA $1F0C
84:9B10   8  16   BNE $84:9B3E      ; A nonzero common gate also skips contact.
84:9B12   8  16   LDA $0C32
84:9B15   8  16   BNE $84:9B28      ; Either player routing flag redirects toward the vehicle.
84:9B17   8  16   LDA $0C30
84:9B1A   8  16   BNE $84:9B28
84:9B1C   8  16   LDX #$0BA8        ; Candidate player record at $0BA8.
84:9B1F   8  16   JSL $849C0E       ; Test overlap.
84:9B23   8  16   BCC $84:9B3E      ; A miss skips the reaction.
84:9B25   8  16   JMP $9D07         ; Continue the player response.
```

### 84:9B79

No contact when the record health is zero.

```asm
; Source    M   X   Instruction       Interpretation
84:9B79   8  16   SEP #$30          ; Restore both widths.
84:9B7B   8   8   LDA #$00          ; Return zero.
84:9B7D   8   8   RTL
```

### 80:D556

Trace the separate stage-actor directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; The type 3 ID is $05 for the producer.
80:D558   8   8   ASL A             ; Scale the actor ID by two.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Actor directory base $F8F3.
```

### 80:F9E0

Boomer Kuwanger body bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F9E0   8   8   JSL $878A7E       ; Enter the linked parent in bank $87.
80:F9E4   8   8   RTS               ; Return to the actor traversal.
```

### 87:8A7E

Resolve the body primary mode.

```asm
; Source    M   X   Instruction       Interpretation
87:8A7E   8   8   LDX $01           ; Load the parent mode.
87:8A80   8   8   JMP ($8A83,X)     ; Combat is offset four.
```

### 87:8C1A

Consume the return signal after the current combat action.

```asm
; Source    M   X   Instruction       Interpretation
87:8C1A   8   8   LDA $33
87:8C1C   8   8   TSB $11
87:8C1E   8   8   LDX $02           ; Read parent action.
87:8C20   8   8   JSR ($8CF2,X)     ; Execute the action before examining a catch.
87:8C23   8   8   LDA $37           ; Check the return byte written by the projectile.
87:8C25   8   8   BEQ $87:8C39      ; No signal means no script reset.
87:8C27   8   8   STZ $37           ; Clear return and outstanding flags together on the signaled path.
87:8C29   8   8   STZ $35
87:8C2B   8   8   LDA $13           ; Save the current post-action timer.
87:8C2D   8   8   PHA
87:8C2E   8   8   LDA $0F
87:8C30   8   8   AND #$7F          ; Use the low flag bits as a selector.
87:8C32   8   8   JSL $848F07       ; Install the parent script.
87:8C36   8   8   PLA
87:8C37   8   8   STA $13           ; Restore the saved duration, overriding the initial value.
87:8C39   8   8   LDA #$0D
87:8C3B   8   8   LDX $3D
87:8C3D   8   8   BEQ $87:8C41
87:8C3F   8   8   LDA #$05
87:8C41   8   8   STA $28           ; Continue with the parent weapon-response row.
```

### 87:90B1

Select the parent script according to the outstanding horn byte.

```asm
; Source    M   X   Instruction       Interpretation
87:90B1   8   8   LDX $35           ; Check parent +$35.
87:90B3   8   8   BEQ $87:90B8      ; With no horn away use the original action index.
87:90B5   8   8   CLC
87:90B6   8   8   ADC #$07          ; Otherwise shift the index by seven.
87:90B8   8   8   TAX
87:90B9   8   8   LDA $C597,X       ; Read the selector from the normal data bank.
87:90BC   8   8   JSL $848F07       ; Install it through the shared routine.
87:90C0   8   8   RTS
```

### 84:9B28

Vehicle contact alternative.

```asm
; Source    M   X   Instruction       Interpretation
84:9B28   8  16   LDA $0E18
84:9B2B   8  16   BEQ $84:9B3E      ; Missing vehicle skips contact.
84:9B2D   8  16   LDA $0E48
84:9B30   8  16   BNE $84:9B3E      ; Respect vehicle inhibition.
84:9B32   8  16   LDX #$0E18
84:9B35   8  16   JSL $849C0E       ; Test the vehicle instead.
84:9B39   8  16   BCC $84:9B3E      ; A miss does not retry the player.
84:9B3B   8  16   JMP $9D7E         ; Enter the vehicle response.
```

### 84:9B3E

No admitted target.

```asm
; Source    M   X   Instruction       Interpretation
84:9B3E   8  16   SEP #$10          ; Restore byte indices and return zero.
84:9B40   8   8   LDA #$00
84:9B42   8   8   RTL
```

### 80:D24D

Schedule the hostile traversal before regular actors.

```asm
; Source    M   X   Instruction       Interpretation
80:D24D   8   8   LDX $1F14         ; Test the hostile hold byte.
80:D250   8   8   BEQ $80:D257      ; Zero runs the ordinary sweep.
80:D252   8   8   JSR $D4C0         ; Nonzero runs the combined restricted sweep.
80:D255   8   8   BRA $80:D25A      ; Join the next decision.
```

### 80:D257

Normal sweep and the intervening pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D257   8   8   JSR $D4A3         ; Run the hostile pool.
80:D25A   8   8   LDX $1F16
80:D25D   8   8   BEQ $80:D264      ; The next pool has its own selector.
80:D25F   8   8   JSR $D316         ; Restricted intervening pass.
80:D262   8   8   BRA $80:D267      ; Join the actor selector test.
```

### 80:D264

Test the body hold independently.

```asm
; Source    M   X   Instruction       Interpretation
80:D264   8   8   JSR $D2F4         ; Ordinary intervening pass.
80:D267   8   8   LDX $1F15         ; Read the main actor selector later.
80:D26A   8   8   BEQ $80:D271      ; Zero permits ordinary actors.
80:D26C   8   8   JSR $D51D         ; Run restricted actors.
80:D26F   8   8   BRA $80:D274      ; Skip the ordinary pass.
```

### 80:D271

Ordinary main actors run after hostiles.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; Dispatch main actors, including the body.
80:D274   8   8   LDA #$80
80:D276   8   8   STA $1F1C         ; Mark the next scheduling interval.
```

### 80:D500

Scan fifteen regular actors.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; First actor base.
80:D505  16   8   TCD
80:D506  16   8   SEP #$30          ; Byte widths for the status test.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip inactive records.
80:D50C   8   8   JSR $D546         ; Enter the regular snapshot and dispatch path.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Step by $40.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Stop below $1228.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Prepare the body for the regular directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Snapshot X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Snapshot Y.
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear its old high admission flag before loading the ID.
```

### 87:8BFC

Body initializes combat flags.

```asm
; Source    M   X   Instruction       Interpretation
87:8BFC   8   8   JSL $849FFE       ; Call the setup service.
87:8C00   8   8   LDA #$04
87:8C02   8   8   STA $01           ; Select combat offset four.
87:8C04   8   8   STZ $02
87:8C06   8   8   STZ $03
87:8C08   8   8   STZ $35           ; No outstanding horn at entry.
87:8C0A   8   8   STZ $37           ; Clear the return signal.
87:8C0C   8   8   STZ $36
87:8C0E   8   8   LDA $1F26
87:8C11   8   8   BEQ $87:8C19      ; Skip the optional request when the gate is zero.
87:8C13   8   8   LDA #$1E
87:8C15   8   8   JSL $8087A2       ; Issue the gated control request.
87:8C19   8   8   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/levels/x1-event-review.md`
- `docs/parity/native-code/x1/x1-boomer-kuwanger.md`
- `docs/parity/native-code/x1/x1-service-80d2c1.md`
- `docs/parity/native-code/x1/x1-service-849b03.md`
- `docs/parity/native-code/x1/x1-actor-batton-m501.md`
- `MegaEDXCore/Research/mmx1-boomer-kuwanger.json`
- `XSharp.Bosses.X1/Controllers/BoomerKuwangerControl.cs`
- `XSharp.Bosses.X1/Controllers/KuwangerChildren.cs`
- `XSharp.Bosses.X1/KuwangerShot.cs`
- `XSharp.Tests/X1KuwangerChildrenTests.cs`
- `XSharp.Tests/X1BoomerKuwangerControlTests.cs`

## Open questions

- The linked byte check reads masked HP only. Parent replacement, slot pressure and a delayed catch under restricted scheduling were not observed. This is a static source comparison, without a replay or managed test execution.
- The C# controller implements the same one-bin tie break and strict post-move catch. It uses wider integer coordinates where the original position writes wrap at 24 bits. Ordinary positions do not establish equivalence across address-sized wrap. The script flag logic alone does not prove the managed fixed 16-step request period.

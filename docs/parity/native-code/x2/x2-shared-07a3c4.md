# X2 — CF-0 defeat pulses override one row of the palette mirror

Entry `$07:A3C4` at file offset `$03A3C4` in the unheadered image. The two byte-width JSRs in the CF-0 owner defeat sequence run after the same palette service. With DBR $06 the helper replaces sixteen words starting at $03A0 with the words at $0400. It copies in descending order and does not touch the pending transfer counter. The service before the pulse reloads a ROM row at the same destination for stage zero, selector five, and requests transfer even on visits that skip this helper. The D register keeps pointing at the owner through both callers, except while the palette service borrows direct page zero.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| CF-0 owner D | +$02 | 1 | Defeat dispatch byte. Offsets $06, $10 and $08 occur in that order. | `07:989D`, `07:994C`, `07:9976` |
| CF-0 owner D | +$33 | 1 | Countdown, decremented once per visit in both phases. | `07:98F6`, `07:9930`, `07:9936`, `07:9950`, `07:9970` |
| CF-0 owner D | +$34 | 1 | Pulses left, also used as the reload interval before decrement. | `07:98F8`, `07:9934`, `07:9946` |
| Low WRAM | $09CC | 1 | Only the low bit controls the second phase pulse. | `07:995C`, `07:995F` |
| Low WRAM | $1F5A | 1 | Bit 7 clear on a plain reload, set after a pulse. The lower seven bits survive both operations. | `07:9929`, `07:993A`, `07:9955`, `07:9964` |
| Low WRAM | $1F1A | 1 | Palette list selector. The traced stage-zero setup writes five. | `07:935F`, `00:B1FA` |
| Low WRAM | $03A0 | 32 | Mirror color indices $50..$5F. Receives the ROM row first and possibly the live row second. | `00:B224`, `07:A3CB` |
| Low WRAM | $0400 | 32 | Live source at mirror color indices $80..$8F. Unchanged by the helper. | `07:A3C8` |
| Low WRAM | $00A1 | 2 | Word increment on list completion. The low byte can wrap to zero without any call to the consumer. | `00:B236` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:98AC` | `27 99` | `07` | `07:9927` | `07:989F` | Countdown-gated pulses. |
| `07:98B6` | `53 99` | `07` | `07:9953` | `07:989F` | Global parity gate. |
| `00:B1F4` | `D1 9D` | `06` | `06:9DD1` | `00:B1F3` | Stage displacement table and common base for both relative lookups. |
| `06:9E9A` | `C0 D3` | `05` | `05:D3C0` | `00:B1FE` | Palette source for stage zero, selector five, read under temporary DBR $05. |
| `07:992D` | `A8 B1 00` | encoded | `00:B1A8` | `07:992C` | Reload the base palette before testing the timer. |
| `07:9940` | `1E 85 00` | encoded | `00:851E` | `07:993F` | Request command $75. |
| `07:9944` | `C4 A3` | `07` | `07:A3C4` | `07:9943` | Substitute the live row over the newly loaded row. |
| `07:9959` | `A8 B1 00` | encoded | `00:B1A8` | `07:9958` | Perform the palette reload on both parities. |
| `07:996A` | `1E 85 00` | encoded | `00:851E` | `07:9969` | Request command $75. |
| `07:996E` | `C4 A3` | `07` | `07:A3C4` | `07:996D` | The identical helper overrides the same destination. |
| `00:B1AE` | `B2 B1` | `00` | `00:B1B2` | `00:B1AD` | Run the ordinary list reader. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:935D

Stage-zero type 3 $0E setup in x2-actor-0e.

```asm
; Source    M   X   Instruction       Interpretation
07:935D   8   8   LDA #$05          ; Palette selector five.
07:935F   8   8   STA $1F1A         ; Hold this setup value in the regression fixture.
```

### 07:989D

The defeat dispatcher indexes a local word table.

```asm
; Source    M   X   Instruction       Interpretation
07:989D   8   8   LDX $02           ; Read the even byte offset with eight-bit X.
07:989F   8   8   JSR ($98A6,X)     ; The two calls to $A3C4 come from offsets six and sixteen.
```

### 07:98F4

Initialize the two timers before the optional fall.

```asm
; Source    M   X   Instruction       Interpretation
07:98F4   8   8   LDA #$14          ; Twenty visits to the first pulse.
07:98F6   8   8   STA $33
07:98F8   8   8   STA $34           ; Twenty pulses total.
```

### 07:9927

Offset six. The period shrinks after each reload.

```asm
; Source    M   X   Instruction       Interpretation
07:9927   8   8   LDA #$80
07:9929   8   8   TRB $1F5A         ; Clear only bit 7 of the handshake.
07:992C   8   8   JSL $00B1A8       ; Reload the base palette before testing the timer.
07:9930   8   8   DEC $33           ; Decrement once, even on the pulse visit.
07:9932   8   8   BNE $07:9952      ; A nonzero result leaves the ROM row in the mirror.
07:9934   8   8   LDA $34
07:9936   8   8   STA $33           ; Reload from the old number of pulses left.
07:9938   8   8   LDA #$80
07:993A   8   8   TSB $1F5A         ; Publish this visit’s pulse.
07:993D   8   8   LDA #$75
07:993F   8   8   JSL $00851E       ; Request command $75.
07:9943   8   8   JSR $A3C4         ; Substitute the live row over the newly loaded row.
07:9946   8   8   DEC $34           ; Count this pulse after copying.
07:9948   8   8   BNE $07:9952
07:994A   8   8   LDA #$10
07:994C   8   8   STA $02           ; Advance to offset $10 only when no pulses remain.
07:994E   8   8   LDA #$3C
07:9950   8   8   STA $33           ; Replace the final reload with 60.
07:9952   8   8   RTS
```

### 07:9953

Offset $10. The continuation in x2-actor-0e initializes the next phase after the last countdown visit.

```asm
; Source    M   X   Instruction       Interpretation
07:9953   8   8   LDA #$80
07:9955   8   8   TRB $1F5A         ; Clear the same handshake bit.
07:9958   8   8   JSL $00B1A8       ; Perform the palette reload on both parities.
07:995C   8   8   LDA $09CC
07:995F   8   8   LSR A             ; Shift the low cursor bit into carry.
07:9960   8   8   BCC $07:9970      ; Even counts skip the pulse.
07:9962   8   8   LDA #$80
07:9964   8   8   TSB $1F5A         ; Raise the pulse on odd counts.
07:9967   8   8   LDA #$75
07:9969   8   8   JSL $00851E       ; Request command $75.
07:996D   8   8   JSR $A3C4         ; The identical helper overrides the same destination.
07:9970   8   8   DEC $33           ; Count all visits, including those without a pulse.
07:9972   8   8   BNE $07:99B6
07:9974   8   8   LDA #$08
07:9976   8   8   STA $02           ; Select offset eight for the following dispatch.
```

### 07:A3C4

The pulse itself. The source is live WRAM. D, DBR, Y, C and V survive.

```asm
; Source    M   X   Instruction       Interpretation
07:A3C4   8   8   REP #$20          ; Widen A only. Entry X width must be eight bits.
07:A3C6  16   8   LDX #$1E          ; Last aligned word of a 32-byte row.
07:A3C8  16   8   LDA $0400,X       ; Read words $041E down through $0400.
07:A3CB  16   8   STA $03A0,X       ; Write words $03BE down through $03A0.
07:A3CE  16   8   DEX               ; Two decrements move back one word.
07:A3CF  16   8   DEX
07:A3D0  16   8   BPL $07:A3C8      ; After offset zero, X wraps to $FE and N terminates the loop.
07:A3D2  16   8   SEP #$20          ; Return to byte A without changing the last DEX flags.
07:A3D4   8   8   RTS               ; RTS leaves X=$FE, N=1, Z=0 and B:A equal to the word at $0400.
```

### 00:B1A8

Palette service entry. See x2-dynamic-trigger for the intermediate row loop.

```asm
; Source    M   X   Instruction       Interpretation
00:B1A8   8   8   PHD               ; Save the owner base.
00:B1A9   8   8   PEA $0000
00:B1AC   8   8   PLD               ; Use direct page zero for scratch.
00:B1AD   8   8   JSR $B1B2         ; Run the ordinary list reader.
00:B1B0   8   8   PLD               ; Restore the owner record before either pulse condition.
00:B1B1   8   8   RTL
```

### 00:B1B2

Ordinary list reader.

```asm
; Source    M   X   Instruction       Interpretation
00:B1B2   8   8   PHP               ; Save processor status, including the original widths.
00:B1B3   8   8   REP #$30
00:B1B5  16  16   STZ $02           ; Extra list displacement is zero at this entry.
00:B1B7  16  16   BRA $00:B1DF
```

### 00:B1F3

Resolve stage zero, selector five. Both directory words are relative to the original $06:9DD1.

```asm
; Source    M   X   Instruction       Interpretation
00:B1F3  16  16   LDA $9DD1,Y       ; Y=0 gives displacement $001A.
00:B1F6  16  16   CLC
00:B1F7  16  16   ADC $00           ; Add twice the selector to obtain $0024.
00:B1F9  16  16   TAY
00:B1FA  16  16   LDA $9DD1,Y       ; The word at $06:9DF5 is $00C9.
00:B1FD  16  16   TAY
00:B1FE  16  16   LDA $9DD1,Y       ; Read $D3C0 at $06:9E9A. The next three-byte stride reaches $FFFF.
00:B201  16  16   CMP #$FFFF
00:B204  16  16   BEQ $00:B236      ; On the sentinel branch to the pending word increment.
```

### 00:B20D

Destination index for the selected row.

```asm
; Source    M   X   Instruction       Interpretation
00:B20D  16  16   LDA $9DD3,Y       ; Read the byte at $06:9E9C with an adjacent byte.
00:B210  16  16   AND #$00FF        ; Keep only $50.
00:B213  16  16   ASL A
00:B214  16  16   TAX               ; Twice $50 is the offset $A0 into the mirror at $0300.
```

### 00:B222

The preceding service normally writes this same row in the opposite order.

```asm
; Source    M   X   Instruction       Interpretation
00:B222  16  16   LDA ($10),Y       ; Indirect source under temporary DBR $05. Y starts at zero.
00:B224  16  16   STA $0300,X       ; For the selected list, write from $03A0 up through $03BE.
```

### 00:B236

Pending request at the common end of a list.

```asm
; Source    M   X   Instruction       Interpretation
00:B236  16  16   INC $00A1         ; Increment a word, even when no pulse follows.
00:B239  16  16   PLP               ; Restore entry status and widths before returning.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-0e.md`
- `docs/parity/native-code/x2/x2-pool-f653-01.md`
- `docs/parity/native-code/x2/x2-dynamic-trigger.md`
- `docs/parity/native-code/x2/x2-service-07d081.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `tools/parity/test_x2_shared_queue.py`

## Open questions

- The regression fixture keeps stage zero and selector five from setup. Use distinct bytes at $0400. The destination first matches the bank-$05 row while +$33 falls from two to one, then matches the live buffer on the pulse. The next non-pulse restores the bank-$05 row. The timed sequence produces 20 pulses in 229 visits from the two counters at 20. The following phase counts 60 visits and samples bit zero of $09CC each time.
- With low $A1=$FF and no intervening consumer, the service increments the word and leaves low $A1 zero. The alternate IRQ consumer at $7E:24F4 described in x2-service-07d081 checks the byte. Its 512-byte transfer from $0300 would include both rows. Which update is visible still depends on IRQ selection, other writers, the live $0400 contents and the moment of the transfer.
- X2BossesModule.Register has no $0E entry. A future CF-0 controller needs to schedule the palette reload before testing either pulse, preserving the independent command, bit 7 handshake and timed transition. No equivalence to another title or current engine rendering is established.

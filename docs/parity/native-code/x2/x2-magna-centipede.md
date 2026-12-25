# X2 — Magna Centipede event routing and attack selection

In X2 USA event $34, the scheduler and the shared event stub double the event ID and role independently. The body then dispatches by unscaled byte offsets for lifetime, action and, for most actions, phase. Idle and the three-shot volley instead test phase as zero or nonzero. Idle gives priority to the hurt timer, then the jump timer, then the attack timer. An intact tail permits one random draw at an attack deadline. Tail loss bypasses that draw, while an exhausted grab still consumes it. The attack masks in ChooseAttack match both 16-byte rows read at $06:CED6, mirrored at $86:CED6. Widths follow the scheduler's SEP #$30 and local REP/SEP changes, with conventional flag widths on return from the external helpers. This static reading supplies state and random-stream checks for XSharp.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Event slot direct page | +$00 | 1 | Slot occupancy. Zero is empty. The alternate scan additionally tests bit 7 to choose action dispatch or conditional display. | `00:D1C9`, `00:D1EB`, `00:D1EF` |
| Event slot direct page | +$0A | 1 | Event ID. The scheduler doubles $34 to $68 for the word at $00:FBF6. | `00:D221`, `00:D223`, `00:D225` |
| Event slot direct page | +$0B | 1 | Role ordinal. Body 0, linked tail 1, pull 2, throw 3. Only this level doubles the ordinal inside event $34. | `04:AB67`, `04:AB69`, `04:AB6B` |
| Event slot direct page | +$01 | 1 | Lifetime offset in bytes. For the body, $00 covers admission and introduction, $02 combat, $04 retirement and $06 defeat. The other roles use only the first three offsets in separate tables. | `04:AB76`, `04:AC7A`, `04:ACD5`, `04:B1FA`, `04:B224`, `04:B28E` |
| Event $34 body direct page | +$02 | 1 | Introduction or combat byte offset, selected by lifetime. The same $08 means the gauge phase before combat and a three-shot volley during combat. | `04:AB95`, `04:AC7C`, `04:ACA9`, `04:AD33`, `04:AD48`, `04:B38F` |
| Event $34 body direct page | +$03 | 1 | Intra-action phase, cleared by the action setter. Idle and volley use 0/1. Recoil tests zero against nonzero. The other combat action tables take even byte offsets directly. | `04:B391`, `04:AD7D`, `04:AD81`, `04:ADFB`, `04:AED9`, `04:AF60`, `04:AF66`, `04:B0C8`, `04:B0D9` |
| Event $34 body direct page | +$08 | 2 | Integer Y coordinate. Jump selection masks out the low byte before adding $00B0. | `00:D217`, `04:ADA0`, `04:ADA2`, `04:ADA5` |
| Event $34 body direct page | +$0C | 2 | Linked actor's 16-bit slot base. The body uses 16-bit X to address its animation mailbox at base plus $10. | `04:B354`, `04:B358`, `04:B37B` |
| Event $34 body direct page | +$0F | 1 | Animation marker. Bit 7 terminates the volley before bit 6 can request shots. | `04:AEE3`, `04:AEE5`, `04:AEEC` |
| Event $34 body direct page | +$10 | 1 | Body timer in updates. The gauge path counts down two updates. While fighting, jump is due on the 60th eligible idle decrement. Recoil can shorten that wait to one. | `04:AC68`, `04:AC6E`, `04:AC80`, `04:AD94`, `04:AD9A`, `04:AF92` |
| Linked tail slot at body +$0C | +$10 | 1 | Pending animation selector. Bit 7 indicates a new request. This belongs to the linked slot, independent of the body's timer at the same offset. | `04:B356`, `04:B358` |
| Event $34 body direct page | +$27 | 1 | Body HP in bits 0 through 6. Gauge increments set bit 7. Attack selection compares the masked value against 16. | `04:AC70`, `04:AC72`, `04:AC9A`, `04:ADD0`, `04:ADD2`, `04:ADD4` |
| Event $34 body direct page | +$2C | 1 | Attack countdown in eligible idle updates. Reset to 20. A jump deadline leaves this byte unchanged. An even frame on recoil completion sets this countdown to one. | `04:AC84`, `04:AD96`, `04:ADBE`, `04:ADC4`, `04:AF96` |
| Event $34 body direct page | +$30 | 1 | Weapon gate byte. The player-HP helper writes $01 for zero masked player HP. Teleport setup writes $42. | `08:E2EE`, `04:B0DF` |
| Event $34 body direct page | +$33 | 1 | In active combat, bit 7 denotes inversion and bit 6 horizontal facing. A word test at +$32 addresses these bits in its high byte. Defeat clears +$33 before reusing bit 7 as a completion gate. | `04:ADB4`, `04:AF70`, `04:ACDB`, `04:B1D2` |
| Event $34 body direct page | +$34 | 1 | Teleport delay initialized to 30 on the idle decision and decremented first during setup. | `04:AD8E`, `04:B102` |
| Event $34 body direct page | +$35 | 1 | Hurt timer. Ordinary and tail-breaking hits write 90 and 120. The common decrement leaves 89 and 119. Teleport setup's 1 similarly reaches 0 on that turn. | `04:ACFD`, `04:AD20`, `04:AD88`, `04:B0E3`, `04:B48D`, `04:B4A2` |
| Event $34 body direct page | +$36 | 1 | Status bits. Bit 0 gates an extra helper after a tail break. Bit 6 controls immediate loss marking. Bit 1 suppresses the body draw. | `04:ACEB`, `04:AD22`, `04:AD24`, `04:AD2A`, `04:AD5E`, `04:AD60`, `04:B70D` |
| Event $34 body direct page | +$39 | 1 | Completed drain count. A drawn grab is replaced by volley at unsigned values 4 and above. | `04:ADF0`, `04:ADF2`, `04:ADF4`, `04:ADF6` |
| WRAM low mirror | $0000 | 1 | Absolute scratch byte containing the selected row offset, 0 or 16. Added to the low random nibble. | `04:ADCD`, `04:ADDA`, `04:ADE4` |
| WRAM low mirror | $09D6 | 2 | Little-endian random state. In binary arithmetic the new high byte is the high byte of three times the old word modulo 65536. The low byte adds that new high byte modulo 256 and is returned in A. | `08:CB45`, `08:CB4A`, `08:CB50`, `08:CB54`, `08:CB57` |
| WRAM low mirror | $09E0 | 2 | Player integer Y. Equality with body page plus $B0 takes the same branch as a smaller Y. | `04:ADA8`, `04:ADAB` |
| WRAM low mirror | $1F55 | 1 | Nonzero indicates tail loss for attack selection. This bypasses the random draw entirely, unlike the drain cap. | `04:ACF7`, `04:AD06`, `04:AD2E`, `04:ADC8`, `04:ADCB`, `04:B0F2` |
| LoROM DBR $06 (mirror $86) | $CED6 | 32 | Two rows of 16 action bytes. For bit i denoting nibble i, HP >= 16 has masks $0D29 for $08, $5052 for $0A and $A284 for $10. Below 16 the masks are $0420, $1002 and $EBDD. These counts describe table entries, independent of random-stream distribution. | `04:ADD6`, `04:ADDA`, `04:ADE1`, `04:ADE4`, `04:ADE8` |
| WRAM low mirror | $1F27 | 1 | Mode byte checked again between slots. A change can route the next slot through the alternate or normal loop. | `00:D1D0`, `00:D1D3`, `00:D1FE`, `00:D201` |
| WRAM low mirror | $1FAD | 1 | Stage selector. $0C bypasses the usual completion check and takes the rematch exit. | `08:E2DF`, `08:E2E2`, `04:B1DA`, `04:B1DF` |
| WRAM low mirror | $1FC7 | 1 | Bit 6 suppresses admission outside rematches. Ordinary completion replaces the full byte with $40. | `04:AB89`, `04:AB8C`, `04:B1E6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:D1CE` | `11 D2` | `00` | `00:D211` | `00:D1CD` | Occupied-slot JSR in the scheduler's program bank. |
| `00:D1F2` | `1B D2` | `00` | `00:D21B` | `00:D1F1` | Alternate dispatch enters the same ID lookup, bypassing the two saved-position writes. |
| `00:FBF6` | `5E FD` | `00` | `00:FD5E` | `00:D225` | Entry $34 in the word table at $FB8E. Bank $00 is the low LoROM mirror of the catalog's $80. |
| `00:FD5F` | `67 AB 04` | encoded | `04:AB67` | `00:FD5E` | The stub has an explicit three-byte target for event $34. |
| `04:AB6E` | `76 AB` | `04` | `04:AB76` | `04:AB6B` | Role table +$00 selects body (role 0). |
| `04:AB70` | `FA B1` | `04` | `04:B1FA` | `04:AB6B` | Role table +$02 selects linked tail (role 1). |
| `04:AB72` | `24 B2` | `04` | `04:B224` | `04:AB6B` | Role table +$04 selects pull (role 2). |
| `04:AB74` | `8E B2` | `04` | `04:B28E` | `04:AB6B` | Role table +$06 selects throw (role 3). |
| `04:AB7B` | `83 AB` | `04` | `04:AB83` | `04:AB78` | Body lifetime +$00 selects admission and introduction. |
| `04:AB7D` | `A5 AC` | `04` | `04:ACA5` | `04:AB78` | Body lifetime +$02 selects combat. |
| `04:AB7F` | `CE B1` | `04` | `04:B1CE` | `04:AB78` | Body lifetime +$04 selects retirement. |
| `04:AB81` | `D2 B1` | `04` | `04:B1D2` | `04:AB78` | Body lifetime +$06 selects defeat. |
| `04:AB84` | `DF E2 08` | encoded | `08:E2DF` | `04:AB83` | Stage comparison called during admission. |
| `04:AB9E` | `A8 AB` | `04` | `04:ABA8` | `04:AB97` | Introduction +$00 selects arrival setup. |
| `04:ABA0` | `F0 AB` | `04` | `04:ABF0` | `04:AB97` | Introduction +$02 selects contraction. |
| `04:ABA2` | `46 AC` | `04` | `04:AC46` | `04:AB97` | Introduction +$04 selects waiting. |
| `04:ABA4` | `54 AC` | `04` | `04:AC54` | `04:AB97` | Introduction +$06 selects posing. |
| `04:ABA6` | `68 AC` | `04` | `04:AC68` | `04:AB97` | Introduction +$08 selects gauge filling. |
| `04:ACA6` | `E5 E2 08` | encoded | `08:E2E5` | `04:ACA5` | The player HP check uses a long subroutine call. |
| `04:ACB3` | `79 B3` | `04` | `04:B379` | `04:ACB2` | Synchronize the linked actor before weapon handling. |
| `04:AD1C` | `8F B3` | `04` | `04:B38F` | `04:AD1B` | Choose the tail break via the shared action setter. |
| `04:AD28` | `0B B7` | `04` | `04:B70B` | `04:AD27` | The previous bit 0 in +$36 gates this helper. |
| `04:AD43` | `8F B3` | `04` | `04:B38F` | `04:AD42` | Choose recoil via the shared action setter. |
| `04:AD46` | `8D B4` | `04` | `04:B48D` | `04:AD45` | Run the hurt timer after the hit path rejoins. |
| `04:AD69` | `7D AD` | `04` | `04:AD7D` | `04:ACAB` | Combat action +$00 selects idle. |
| `04:AD6B` | `FB AD` | `04` | `04:ADFB` | `04:ACAB` | Combat action +$02 selects jump. |
| `04:AD6D` | `51 AE` | `04` | `04:AE51` | `04:ACAB` | Combat action +$04 selects landing. |
| `04:AD6F` | `8F AE` | `04` | `04:AE8F` | `04:ACAB` | Combat action +$06 selects flip. |
| `04:AD71` | `D5 AE` | `04` | `04:AED5` | `04:ACAB` | Combat action +$08 selects three-shot volley. |
| `04:AD73` | `FA AE` | `04` | `04:AEFA` | `04:ACAB` | Combat action +$0A selects tail volley. |
| `04:AD75` | `60 AF` | `04` | `04:AF60` | `04:ACAB` | Combat action +$0C selects recoil. |
| `04:AD77` | `A3 AF` | `04` | `04:AFA3` | `04:ACAB` | Combat action +$0E selects tail break. |
| `04:AD79` | `D4 AF` | `04` | `04:AFD4` | `04:ACAB` | Combat action +$10 selects grab. |
| `04:AD7B` | `C8 B0` | `04` | `04:B0C8` | `04:ACAB` | Combat action +$12 selects teleport. |
| `04:AD86` | `52 B3` | `04` | `04:B352` | `04:AD85` | Enter the linked animation selector with the idle pose. |
| `04:ADBC` | `8F B3` | `04` | `04:B38F` | `04:ADBB` | Jump to the shared action and phase writer. |
| `04:ADDE` | `42 CB 08` | encoded | `08:CB42` | `04:ADDD` | The intact-tail attack decision consumes the shared random byte. |
| `04:AE00` | `06 AE` | `04` | `04:AE06` | `04:ADFD` | Jump +$00 selects phase 0. |
| `04:AE02` | `12 AE` | `04` | `04:AE12` | `04:ADFD` | Jump +$02 selects phase 1. |
| `04:AE04` | `44 AE` | `04` | `04:AE44` | `04:ADFD` | Jump +$04 selects phase 2. |
| `04:AE56` | `5C AE` | `04` | `04:AE5C` | `04:AE53` | Landing +$00 selects phase 0. |
| `04:AE58` | `65 AE` | `04` | `04:AE65` | `04:AE53` | Landing +$02 selects phase 1. |
| `04:AE5A` | `80 AE` | `04` | `04:AE80` | `04:AE53` | Landing +$04 selects phase 2. |
| `04:AE94` | `06 AE` | `04` | `04:AE06` | `04:AE91` | Flip +$00 selects phase 0. |
| `04:AE96` | `9A AE` | `04` | `04:AE9A` | `04:AE91` | Flip +$02 selects phase 1. |
| `04:AE98` | `C0 AE` | `04` | `04:AEC0` | `04:AE91` | Flip +$04 selects phase 2. |
| `04:AEFF` | `09 AF` | `04` | `04:AF09` | `04:AEFC` | Tail volley +$00 selects phase 0. |
| `04:AF01` | `12 AF` | `04` | `04:AF12` | `04:AEFC` | Tail volley +$02 selects phase 1. |
| `04:AF03` | `22 AF` | `04` | `04:AF22` | `04:AEFC` | Tail volley +$04 selects phase 2. |
| `04:AF05` | `3E AF` | `04` | `04:AF3E` | `04:AEFC` | Tail volley +$06 selects phase 3. |
| `04:AF07` | `54 AF` | `04` | `04:AF54` | `04:AEFC` | Tail volley +$08 selects phase 4. |
| `04:AF9B` | `8F B3` | `04` | `04:B38F` | `04:AF9A` | Both frame-parity paths commit landing through the same action setter. |
| `04:AFA8` | `64 AF` | `04` | `04:AF64` | `04:AFA5` | Tail break +$00 selects phase 0. |
| `04:AFAA` | `AE AF` | `04` | `04:AFAE` | `04:AFA5` | Tail break +$02 selects phase 1. |
| `04:AFAC` | `BC AF` | `04` | `04:AFBC` | `04:AFA5` | Tail break +$04 selects phase 2. |
| `04:AFD9` | `E9 AF` | `04` | `04:AFE9` | `04:AFD6` | Grab +$00 selects phase 0. |
| `04:AFDB` | `F6 AF` | `04` | `04:AFF6` | `04:AFD6` | Grab +$02 selects phase 1. |
| `04:AFDD` | `0C B0` | `04` | `04:B00C` | `04:AFD6` | Grab +$04 selects phase 2. |
| `04:AFDF` | `39 B0` | `04` | `04:B039` | `04:AFD6` | Grab +$06 selects phase 3. |
| `04:AFE1` | `72 B0` | `04` | `04:B072` | `04:AFD6` | Grab +$08 selects phase 4. |
| `04:AFE3` | `8B B0` | `04` | `04:B08B` | `04:AFD6` | Grab +$0A selects phase 5. |
| `04:AFE5` | `97 B0` | `04` | `04:B097` | `04:AFD6` | Grab +$0C selects phase 6. |
| `04:AFE7` | `AE B0` | `04` | `04:B0AE` | `04:AFD6` | Grab +$0E selects phase 7. |
| `04:B0CD` | `D7 B0` | `04` | `04:B0D7` | `04:B0CA` | Teleport +$00 selects setup. |
| `04:B0CF` | `02 B1` | `04` | `04:B102` | `04:B0CA` | Teleport +$02 selects delay. |
| `04:B0D1` | `11 B1` | `04` | `04:B111` | `04:B0CA` | Teleport +$04 selects expansion. |
| `04:B0D3` | `64 B1` | `04` | `04:B164` | `04:B0CA` | Teleport +$06 selects movement. |
| `04:B0D5` | `92 B1` | `04` | `04:B192` | `04:B0CA` | Teleport +$08 selects reentry. |
| `04:B1FF` | `05 B2` | `04` | `04:B205` | `04:B1FC` | Linked tail lifetime +$00 selects initialization. |
| `04:B201` | `13 B2` | `04` | `04:B213` | `04:B1FC` | Linked tail lifetime +$02 selects active updates. |
| `04:B203` | `CE B1` | `04` | `04:B1CE` | `04:B1FC` | Linked tail lifetime +$04 selects retirement. |
| `04:B229` | `2F B2` | `04` | `04:B22F` | `04:B226` | Pull lifetime +$00 selects initialization. |
| `04:B22B` | `47 B2` | `04` | `04:B247` | `04:B226` | Pull lifetime +$02 selects active updates. |
| `04:B22D` | `CE B1` | `04` | `04:B1CE` | `04:B226` | Pull lifetime +$04 selects retirement. |
| `04:B293` | `99 B2` | `04` | `04:B299` | `04:B290` | Throw lifetime +$00 selects initialization. |
| `04:B295` | `BB B2` | `04` | `04:B2BB` | `04:B290` | Throw lifetime +$02 selects active updates. |
| `04:B297` | `CE B1` | `04` | `04:B1CE` | `04:B290` | Throw lifetime +$04 selects retirement. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8036

Identify the initial data bank independently of the program-bank dispatches.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; The earlier REP at $00:801E leaves both registers wide. Select byte widths before pushing a single bank byte.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Install bank $06. The upper half of this bank mirrors $86 in the reviewed LoROM.
```

### 00:D1C1

Visit the normal event slots at $0D18 through $1098 in $40-byte increments.

```asm
; Source    M   X   Instruction       Interpretation
00:D1C1   8   8   REP #$20          ; Widen A before loading the first slot base. Incoming widths are immaterial to REP here.
00:D1C3  16   8   LDA #$0D18
00:D1C6  16   8   TCD               ; Install the slot address as the direct page on entry and on each loop iteration.
00:D1C7  16   8   SEP #$30          ; Select byte accumulator and index registers before testing slot activity.
00:D1C9   8   8   LDA $00
00:D1CB   8   8   BEQ $00:D1D0      ; Skip the call for a zero slot flag.
00:D1CD   8   8   JSR $D211         ; Snapshot position and run the handler for this occupied slot.
00:D1D0   8   8   LDA $1F27
00:D1D3   8   8   BNE $00:D1FE      ; A nonzero $1F27 diverts the scan to the alternate loop's increment.
00:D1D5   8   8   REP #$21          ; Select 16-bit A and clear carry for the address addition.
00:D1D7  16   8   TDC
00:D1D8  16   8   ADC #$0040
00:D1DB  16   8   CMP #$10D8        ; $10D8 is the exclusive upper limit, giving 15 slots.
00:D1DE  16   8   BCC $00:D1C6      ; Continue with the computed direct page while below the limit.
00:D1E0  16   8   SEP #$30          ; Restore byte widths at the ordinary exit.
00:D1E2   8   8   RTS
```

### 00:D1E3

Alternate event scan calls only occupied slots with bit 7 set.

```asm
; Source    M   X   Instruction       Interpretation
00:D1E3   8   8   REP #$20          ; Widen A to seed the first direct page.
00:D1E5  16   8   LDA #$0D18
00:D1E8  16   8   TCD               ; Select the slot.
00:D1E9  16   8   SEP #$30          ; Restore both byte widths.
00:D1EB   8   8   LDA $00
00:D1ED   8   8   BEQ $00:D1FE      ; Skip empty slots.
00:D1EF   8   8   BPL $00:D1F6      ; Positive active flags take the conditional display path.
00:D1F1   8   8   JSR $D21B         ; Negative active flags enter event dispatch after the coordinate snapshots.
00:D1F4   8   8   BRA $00:D1FE      ; Continue to the shared increment decision.
```

### 00:D1F6

Conditionally process a positive slot while in the alternate scan.

```asm
; Source    M   X   Instruction       Interpretation
00:D1F6   8   8   LDA $0E
00:D1F8   8   8   BPL $00:D1FE      ; Bypass the helper if +$0E bit 7 is clear.
00:D1FA   8   8   JSL $00D834       ; Call the separate slot-display path.
```

### 00:D1FE

Allow a change of scan mode between successive slots.

```asm
; Source    M   X   Instruction       Interpretation
00:D1FE   8   8   LDA $1F27         ; Re-read the mode after processing this slot.
00:D201   8   8   BEQ $00:D1D0      ; Zero returns to the normal loop's increment decision.
00:D203   8   8   REP #$21          ; Use word addition without a carry-in.
00:D205  16   8   TDC
00:D206  16   8   ADC #$0040
00:D209  16   8   CMP #$10D8
00:D20C  16   8   BCC $00:D1E8      ; Continue in the alternate loop below the same exclusive limit.
00:D20E  16   8   SEP #$30          ; Restore byte widths for the return.
00:D210   8   8   RTS
```

### 00:D211

Save integer position and index the event table in the current program bank.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05           ; Read the 16-bit X coordinate.
00:D215  16   8   STA $22           ; Preserve the pre-update X coordinate.
00:D217  16   8   LDA $08
00:D219  16   8   STA $24           ; Preserve the pre-update Y coordinate.
00:D21B  16   8   SEP #$20          ; The alternate scan enters here without taking new position snapshots.
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear bit 7 in the slot flags.
00:D221   8   8   LDA $0A           ; Read the event ID as a byte.
00:D223   8   8   ASL A             ; Form twice the ID in byte arithmetic. ID $34 gives $68.
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Jump through the little-endian word at $FB8E plus the byte offset. The stub returns to the scheduler.
```

### 00:FD5E

Enter the shared role dispatcher from the event $34 stub.

```asm
; Source    M   X   Instruction       Interpretation
00:FD5E   8   8   JSL $04AB67       ; JSL fixes the new program bank at $04 for the role and body tables.
00:FD62   8   8   RTS               ; Return to the scheduler after the role's long return.
```

### 04:AB67

Decode the role ordinal before selecting one of four program-bank words.

```asm
; Source    M   X   Instruction       Interpretation
04:AB67   8   8   LDA $0B           ; Read slot role $00 through $03.
04:AB69   8   8   ASL A             ; Convert the ordinal to a two-byte table offset.
04:AB6A   8   8   TAX
04:AB6B   8   8   JMP ($AB6E,X)     ; Jump via $04:AB6E plus X. There is no bounds check.
```

### 04:AB76

Body lifetime selector.

```asm
; Source    M   X   Instruction       Interpretation
04:AB76   8   8   LDX $01           ; Load the lifetime byte directly, with no doubling.
04:AB78   8   8   JMP ($AB7B,X)     ; Jump through one of four bank $04 words using offsets $00, $02, $04 or $06.
```

### 04:AB83

Check stage and prior completion before running the introduction.

```asm
; Source    M   X   Instruction       Interpretation
04:AB83   8   8   JSL $08E2DF       ; Compare stage with $0C in the shared helper.
04:AB87   8   8   BEQ $04:AB95      ; A rematch bypasses the defeat flag.
04:AB89   8   8   BIT $1FC7         ; BIT copies $1FC7 bit 6 into V.
04:AB8C   8   8   BVC $04:AB95      ; A clear flag permits admission.
04:AB8E   8   8   INC $1F36         ; Count the already-cleared encounter before retiring the slot.
04:AB91   8   8   JML $00DB5C       ; Transfer to the common retirement routine.
```

### 04:AB95

Run an introduction phase and issue the ordinary display call.

```asm
; Source    M   X   Instruction       Interpretation
04:AB95   8   8   LDX $02           ; Before active combat, +$02 indexes the introduction table.
04:AB97   8   8   JSR ($AB9E,X)     ; Call one of five handlers by an existing word offset.
04:AB9A   8   8   JML $00D859       ; Continue to display even on a phase change.
```

### 04:AC68

Complete gauge filling before switching the lifetime selector to combat.

```asm
; Source    M   X   Instruction       Interpretation
04:AC68   8   8   DEC $10           ; Decrement the gauge delay used before combat.
04:AC6A   8   8   BNE $04:ACA2      ; A nonzero delay skips the HP test and advances animation.
04:AC6C   8   8   LDA #$02
04:AC6E   8   8   STA $10           ; Reload two updates even when the gauge is already full.
04:AC70   8   8   LDA $27
04:AC72   8   8   AND #$7F          ; Ignore the high bit for the gauge count.
04:AC74   8   8   CMP #$20
04:AC76   8   8   BNE $04:AC97      ; Increment HP on inequality. The update that first writes 32 does not change lifetime yet.
04:AC78   8   8   LDA #$02
04:AC7A   8   8   STA $01           ; Commit active lifetime $02 after the next two-update interval.
04:AC7C   8   8   STZ $02           ; The introduction selector becomes action $00, idle.
04:AC7E   8   8   LDA #$3C
04:AC80   8   8   STA $10           ; Seed the jump countdown with 60.
04:AC82   8   8   LDA #$14
04:AC84   8   8   STA $2C           ; Seed the attack countdown with 20.
04:AC86   8   8   JSL $08DD02       ; Invoke the common fight-start helper before returning to introduction display.
04:AC8A   8   8   LDA $001F39
04:AC8E   8   8   BEQ $04:AC96      ; Skip the additional request when the global gate is zero.
04:AC90   8   8   LDA #$1A
04:AC92   8   8   JSL $008457       ; Submit request $1A through the common helper.
04:AC96   8   8   RTS
```

### 04:AC97

Increment the gauge or advance between ticks.

```asm
; Source    M   X   Instruction       Interpretation
04:AC97   8   8   INC A
04:AC98   8   8   ORA #$80
04:AC9A   8   8   STA $27           ; Store the incremented HP with bit 7 set.
04:AC9C   8   8   LDA #$15
04:AC9E   8   8   JSL $00851E       ; Submit the gauge tick request.
04:ACA2   8   8   JMP $B394         ; Tail-call the animation advance wrapper.
```

### 04:ACA5

Run the active action, terrain and linked actor updates before checking hits.

```asm
; Source    M   X   Instruction       Interpretation
04:ACA5   8   8   JSL $08E2E5       ; Handle zero player HP without skipping action dispatch.
04:ACA9   8   8   LDX $02           ; The selector is already the byte offset into the action table.
04:ACAB   8   8   JSR ($AD69,X)     ; Call the chosen handler. Its RTS resumes at terrain correction.
04:ACAE   8   8   JSL $08CD5E       ; Correct the resulting position against terrain.
04:ACB2   8   8   JSR $B379         ; Synchronize the linked tail before the weapon pass.
04:ACB5   8   8   JSL $08D79A       ; Evaluate weapon contacts.
04:ACB9   8   8   BNE $04:ACBE      ; A nonzero result continues to hit classification.
04:ACBB   8   8   JMP $AD45         ; A zero result skips the hit paths and joins the post-action checks.
```

### 04:ACBE

A negative hit result commits defeat and exits before the ordinary post-action path.

```asm
; Source    M   X   Instruction       Interpretation
04:ACBE   8   8   BPL $04:ACFB      ; After the nonzero test, positive results take the surviving-hit branch.
04:ACC0   8   8   LDA $7F8348
04:ACC4   8   8   AND #$3F
04:ACC6   8   8   ORA $1F2D
04:ACC9   8   8   STA $11           ; Replace orientation and palette bits from the saved attributes and hit state.
04:ACCB   8   8   JSR $B2EB         ; Request impact feedback.
04:ACCE   8   8   LDA #$06
04:ACD0   8   8   STA $12           ; Store $06 in the body status byte.
04:ACD2   8   8   STA $1F1D         ; Publish $06 to the encounter state.
04:ACD5   8   8   STA $01           ; Set lifetime $06 so the next update enters defeat.
04:ACD7   8   8   STZ $02           ; Clear the previous action.
04:ACD9   8   8   STZ $03           ; Clear its phase.
04:ACDB   8   8   STZ $33           ; Clear the body's orientation flags.
04:ACDD   8   8   STZ $0A33         ; Clear $0A33.
04:ACE0   8   8   STZ $0A32         ; Clear $0A32.
04:ACE3   8   8   STZ $1FAC         ; Clear $1FAC before the pose change.
04:ACE6   8   8   LDA #$12
04:ACE8   8   8   JSR $B352         ; Request selector $12 via the linked animation helper.
04:ACEB   8   8   BIT $36
04:ACED   8   8   BVS $04:ACF7      ; Skip tail cleanup if flag bit 6 is set.
04:ACEF   8   8   LDA $1F55
04:ACF2   8   8   BNE $04:ACF7      ; Also skip cleanup if the tail-loss byte was already set.
04:ACF4   8   8   JSR $B4B1         ; Invoke the conditional tail cleanup.
04:ACF7   8   8   INC $1F55         ; Increment the shared tail-loss byte even on the skipped paths.
04:ACFA   8   8   RTL               ; Exit before timer and player-contact handling.
```

### 04:ACFB

On survival, distinguish a fresh tail break from an ordinary hit.

```asm
; Source    M   X   Instruction       Interpretation
04:ACFB   8   8   LDA #$5A
04:ACFD   8   8   STA $35           ; Set a 90-update hurt timer before the shared decrement.
04:ACFF   8   8   JSR $B2EB         ; Request impact feedback.
04:AD02   8   8   LDA #$05
04:AD04   8   8   STA $28           ; Select row 5 while hurt.
04:AD06   8   8   LDA $1F55
04:AD09   8   8   BNE $04:AD33      ; An already broken tail bypasses the special weapon checks.
04:AD0B   8   8   LDA $1F2F
04:AD0E   8   8   CMP #$1B
04:AD10   8   8   BEQ $04:AD16      ; Weapon $1B takes the break path.
04:AD12   8   8   CMP #$20
04:AD14   8   8   BNE $04:AD33      ; Only $20 also reaches the break path.
04:AD16   8   8   STZ $1FAC         ; Clear the encounter byte before changing actions.
04:AD19   8   8   LDA #$0E
04:AD1B   8   8   JSR $B38F         ; Commit action $0E and reset phase.
04:AD1E   8   8   LDA #$78
04:AD20   8   8   STA $35           ; Replace 90 with 120 for a tail break.
04:AD22   8   8   LDA $36
04:AD24   8   8   LSR A             ; Shift the old bit 0 into carry.
04:AD25   8   8   BCC $04:AD2A      ; Skip the extra helper if that bit was clear.
04:AD27   8   8   JSR $B70B         ; Run the flagged cleanup helper.
04:AD2A   8   8   BIT $36
04:AD2C   8   8   BVC $04:AD45      ; A clear bit 6 joins the common exit without incrementing $1F55 here.
04:AD2E   8   8   INC $1F55         ; When bit 6 is set, mark tail loss immediately.
04:AD31   8   8   BRA $04:AD45      ; Rejoin the timer pass.
```

### 04:AD33

Allow a surviving ordinary hit to replace most actions.

```asm
; Source    M   X   Instruction       Interpretation
04:AD33   8   8   LDA $02           ; Read the action after its handler has returned.
04:AD35   8   8   CMP #$0A
04:AD37   8   8   BEQ $04:AD45      ; Keep a tail volley in progress.
04:AD39   8   8   CMP #$10
04:AD3B   8   8   BEQ $04:AD45      ; Keep a grab in progress.
04:AD3D   8   8   STZ $1FAC         ; Clear $1FAC on the remaining path.
04:AD40   8   8   LDA #$0C
04:AD42   8   8   JSR $B38F         ; Commit recoil $0C and reset phase before contact testing.
```

### 04:AD45

Re-read the final action before player contact and drawing.

```asm
; Source    M   X   Instruction       Interpretation
04:AD45   8   8   JSR $B48D         ; Tick the hurt timer after the weapon branch, including the hit update.
04:AD48   8   8   LDA $02           ; Use the resulting action byte even if the earlier handler selected a new action.
04:AD4A   8   8   CMP #$10
04:AD4C   8   8   BEQ $04:AD56      ; Grab bypasses ordinary body contact.
04:AD4E   8   8   CMP #$12
04:AD50   8   8   BEQ $04:AD56      ; Teleport also bypasses body contact.
04:AD52   8   8   JSL $08D752       ; All other actions run the player-contact helper.
04:AD56   8   8   JSR $B6A2         ; Process persistent drain effects even when contact was skipped.
04:AD59   8   8   LDA $11
04:AD5B   8   8   JSR $B2E4         ; Merge orientation into the display flags.
04:AD5E   8   8   LDA $36
04:AD60   8   8   BIT #$02
04:AD62   8   8   BNE $04:AD68      ; Bit 1 skips the body draw.
04:AD64   8   8   JML $00D859       ; Tail-call the common display routine.
```

### 04:AD68

Return with the body hidden.

```asm
; Source    M   X   Instruction       Interpretation
04:AD68   8   8   RTL               ; The drain pass has already run.
```

### 04:AD7D

Spend the first idle update setting the animation.

```asm
; Source    M   X   Instruction       Interpretation
04:AD7D   8   8   LDX $03           ; Test phase as a byte, without interpreting it as a pointer offset.
04:AD7F   8   8   BNE $04:AD88      ; Only nonzero phases evaluate timers.
04:AD81   8   8   INC $03           ; Advance from 0 to 1.
04:AD83   8   8   LDA #$00
04:AD85   8   8   JMP $B352         ; Select pose zero and return through the animation helper.
```

### 04:AD88

The hurt countdown takes priority over both decision timers.

```asm
; Source    M   X   Instruction       Interpretation
04:AD88   8   8   LDA $35
04:AD8A   8   8   BEQ $04:AD94      ; Only a zero hurt timer reaches the jump test.
04:AD8C   8   8   LDA #$1E
04:AD8E   8   8   STA $34           ; Store the 30-update teleport delay.
04:AD90   8   8   LDX #$12          ; Choose action $12.
04:AD92   8   8   BRA $04:ADBA      ; Commit via the same setter as the other decisions. The gate is written by teleport setup on a subsequent dispatch.
```

### 04:AD94

When the jump timer expires, compare the player against the body's Y page before considering any attack.

```asm
; Source    M   X   Instruction       Interpretation
04:AD94   8   8   DEC $10           ; Predecrement the jump timer.
04:AD96   8   8   BNE $04:ADBE      ; Only a nonzero result reaches the attack countdown.
04:AD98   8   8   LDA #$3C
04:AD9A   8   8   STA $10           ; Reload 60, leaving the attack timer untouched this tick.
04:AD9C   8   8   REP #$21          ; Clear carry and widen only A. The following LDY still takes a one-byte immediate.
04:AD9E  16   8   LDY #$00
04:ADA0  16   8   LDA $08           ; Read integer body Y as a word.
04:ADA2  16   8   AND #$FF00        ; Keep its high byte.
04:ADA5  16   8   ADC #$00B0        ; Compute the reference height at page base plus $B0.
04:ADA8  16   8   CMP $09E0
04:ADAB  16   8   BCS $04:ADAF      ; On unsigned reference >= player Y, including equality, retain Y register zero.
04:ADAD  16   8   LDY #$80          ; The player is strictly below that height. Set bit 7 in the index value.
04:ADAF  16   8   SEP #$20          ; Restore byte A before transferring the result.
04:ADB1   8   8   LDX #$02          ; Default to action $02.
04:ADB3   8   8   TYA
04:ADB4   8   8   EOR $33           ; Compare the side of the threshold against orientation bit 7.
04:ADB6   8   8   BPL $04:ADBA      ; Matching bits preserve jump. Mismatched bits select flip.
04:ADB8   8   8   LDX #$06          ; Select flip $06.
04:ADBA   8   8   TXA               ; All idle decision paths converge here with the chosen offset in X.
04:ADBB   8   8   JMP $B38F         ; Tail-call the action setter. Its RTS goes back to the terrain pass.
```

### 04:ADBE

Resolve an attack deadline with a conditional random draw and two 16-entry rows.

```asm
; Source    M   X   Instruction       Interpretation
04:ADBE   8   8   DEC $2C           ; Only reached when the jump timer did not expire.
04:ADC0   8   8   BNE $04:ADFA      ; A nonzero attack timer returns without a draw or phase change.
04:ADC2   8   8   LDA #$14
04:ADC4   8   8   STA $2C           ; Reload 20 before inspecting the tail.
04:ADC6   8   8   LDX #$08          ; Preselect the three-shot volley.
04:ADC8   8   8   LDA $1F55
04:ADCB   8   8   BNE $04:ADBA      ; A lost tail commits $08 without advancing the random state.
04:ADCD   8   8   STZ $0000         ; Use absolute scratch $0000 for the row offset. This is distinct from slot +$00.
04:ADD0   8   8   LDA $27
04:ADD2   8   8   AND #$7F          ; Remove HP bit 7.
04:ADD4   8   8   CMP #$10
04:ADD6   8   8   BCS $04:ADDD      ; 16 HP and above retain row offset zero.
04:ADD8   8   8   LDA #$10
04:ADDA   8   8   STA $0000         ; Below 16 HP select row offset $10.
04:ADDD   8   8   JSL $08CB42       ; Advance the random state exactly once for an intact tail.
04:ADE1   8   8   AND #$0F          ; Keep the low nibble.
04:ADE3   8   8   CLC
04:ADE4   8   8   ADC $0000         ; Add row offset after clearing carry. The final index lies in $00 through $1F.
04:ADE7   8   8   TAX
04:ADE8   8   8   LDA $CED6,X       ; Read an action byte at DBR:$CED6+X. At $06/$86 the two rows contain 6/5/5 and 2/2/12 choices of volley, tail volley and grab.
04:ADEB   8   8   TAX               ; Copy the table value into the dispatch offset register.
04:ADEC   8   8   CMP #$10
04:ADEE   8   8   BNE $04:ADBA      ; Non-grab choices commit immediately.
04:ADF0   8   8   LDA $39           ; Only a grab tests completed drains.
04:ADF2   8   8   CMP #$04
04:ADF4   8   8   BCC $04:ADBA      ; Fewer than four drains preserve the draw.
04:ADF6   8   8   LDX #$08          ; At four or more drains replace grab with volley, without drawing again.
04:ADF8   8   8   BRA $04:ADBA      ; Commit through the common TXA and setter.
```

### 04:ADFA

No action selected.

```asm
; Source    M   X   Instruction       Interpretation
04:ADFA   8   8   RTS               ; Return to the active terrain and hit passes with the current action unchanged.
```

### 04:ADFB

Jump phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:ADFB   8   8   LDX $03           ; Read +$03 as a byte offset into the 3-word phase table.
04:ADFD   8   8   JMP ($AE00,X)     ; Jump through the selected bank $04 word without scaling the index.
```

### 04:AE06

Common jump and flip entry.

```asm
; Source    M   X   Instruction       Interpretation
04:AE06   8   8   LDA #$02
04:AE08   8   8   STA $03           ; Both actions store offset $02 before the tables diverge.
04:AE0A   8   8   JSR $B399         ; Face the player.
04:AE0D   8   8   LDA #$01
04:AE0F   8   8   JMP $B352         ; Start selector $01 through the linked animation handler.
```

### 04:AE51

Landing phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:AE51   8   8   LDX $03           ; Read +$03 as a byte offset into the 3-word phase table.
04:AE53   8   8   JMP ($AE56,X)     ; Jump through the selected bank $04 word without scaling the index.
```

### 04:AE8F

Flip phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:AE8F   8   8   LDX $03           ; Read +$03 as a byte offset into the 3-word phase table.
04:AE91   8   8   JMP ($AE94,X)     ; The first target is shared with jump. Subsequent targets differ.
```

### 04:AED5

Three-shot volley uses a zero test instead of a word table.

```asm
; Source    M   X   Instruction       Interpretation
04:AED5   8   8   LDX $03
04:AED7   8   8   BNE $04:AEE3      ; Any nonzero phase enters marker handling.
04:AED9   8   8   INC $03           ; Increment phase to 1, a valid value for this particular action.
04:AEDB   8   8   JSR $B399         ; Face the player.
04:AEDE   8   8   LDA #$06
04:AEE0   8   8   JMP $B352         ; Start selector $06.
```

### 04:AEE3

Check the end marker first.

```asm
; Source    M   X   Instruction       Interpretation
04:AEE3   8   8   BIT $0F           ; Copy animation marker bits 7 and 6 into the processor flags.
04:AEE5   8   8   BPL $04:AEEC      ; Only a clear end bit reaches the cue test.
04:AEE7   8   8   LDA #$00
04:AEE9   8   8   JMP $B38F         ; An end marker returns to idle through the shared setter.
```

### 04:AEEC

Only a nonterminal marker can fire a volley.

```asm
; Source    M   X   Instruction       Interpretation
04:AEEC   8   8   BVC $04:AEF7      ; A clear marker bit 6 skips both requests.
04:AEEE   8   8   LDA #$7B
04:AEF0   8   8   JSL $00851E       ; Request the volley cue.
04:AEF4   8   8   JSR $B404         ; Request projectile creation before animation advances.
04:AEF7   8   8   JMP $B394         ; Advance the animation whether or not the cue was present.
```

### 04:AEFA

Tail volley phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:AEFA   8   8   LDX $03           ; Read +$03 as a byte offset into the 5-word phase table.
04:AEFC   8   8   JMP ($AEFF,X)     ; Jump through the selected bank $04 word without scaling the index.
```

### 04:AF60

Recoil uses a zero test even though setup stores the value 2.

```asm
; Source    M   X   Instruction       Interpretation
04:AF60   8   8   LDX $03           ; Read the phase on the recoil path.
04:AF62   8   8   BNE $04:AF86      ; A nonzero phase skips the entry shared with tail break.
```

### 04:AF64

Common recoil and tail-break launch.

```asm
; Source    M   X   Instruction       Interpretation
04:AF64   8   8   LDA #$02
04:AF66   8   8   STA $03           ; Advance phase to $02. This value indexes a table for tail break and serves as a nonzero flag for recoil.
04:AF68   8   8   JSR $B399         ; Orient toward the player before deriving velocity.
04:AF6B   8   8   REP #$20          ; Use a word for 8.8 velocity.
04:AF6D  16   8   LDA #$0100
04:AF70  16   8   BIT $32
04:AF72  16   8   BVC $04:AF77      ; A clear bit 6 of +$33 leaves positive horizontal velocity.
04:AF74  16   8   LDA #$FF00
04:AF77  16   8   STA $1A           ; Write the signed horizontal component.
04:AF79  16   8   LDA #$0331
04:AF7C  16   8   JSR $B3F9         ; Apply the orientation-dependent sign to the vertical launch.
04:AF7F  16   8   SEP #$20          ; Return to byte arithmetic.
04:AF81   8   8   LDA #$12
04:AF83   8   8   JMP $B352         ; Select animation $12 through the linked helper.
```

### 04:AF86

Recoil completion arms an imminent jump or attack according to frame parity.

```asm
; Source    M   X   Instruction       Interpretation
04:AF86   8   8   LDA $0F
04:AF88   8   8   BPL $04:AF9D      ; A clear end marker keeps recoil active.
04:AF8A   8   8   LDX #$01
04:AF8C   8   8   LDA $09CC
04:AF8F   8   8   LSR A
04:AF90   8   8   BCC $04:AF96      ; After the shift, a clear carry denotes an even $09CC and selects the attack timer.
04:AF92   8   8   STX $10           ; An odd $09CC sets the jump countdown to one eligible idle decrement.
04:AF94   8   8   BRA $04:AF98      ; Skip the attack write and join the landing transition.
```

### 04:AF96

Even recoil completion and common landing selection.

```asm
; Source    M   X   Instruction       Interpretation
04:AF96   8   8   STX $2C           ; Store one in the attack countdown on the even path.
04:AF98   8   8   LDA #$04          ; Both paths select action $04.
04:AF9A   8   8   JMP $B38F         ; Reset phase through the common action setter.
```

### 04:AF9D

Continue recoil before the terminal marker.

```asm
; Source    M   X   Instruction       Interpretation
04:AF9D   8   8   JSR $B3EB         ; Update movement while the animation is unfinished.
04:AFA0   8   8   JMP $B394         ; Tail-call the animation advance wrapper.
```

### 04:AFA3

Tail break phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:AFA3   8   8   LDX $03           ; Read +$03 as a byte offset into the 3-word phase table.
04:AFA5   8   8   JMP ($AFA8,X)     ; The first target enters recoil setup directly at $04:AF64.
```

### 04:AFD4

Grab phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:AFD4   8   8   LDX $03           ; Read +$03 as a byte offset into the 8-word phase table.
04:AFD6   8   8   JMP ($AFD9,X)     ; Jump through the selected bank $04 word without scaling the index.
```

### 04:B0C8

Teleport phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:B0C8   8   8   LDX $03           ; Read +$03 as a byte offset into the 5-word phase table.
04:B0CA   8   8   JMP ($B0CD,X)     ; Setup falls through into the delay target on the same turn.
```

### 04:B0D7

Teleport setup enters the delay phase immediately.

```asm
; Source    M   X   Instruction       Interpretation
04:B0D7   8   8   LDA #$02
04:B0D9   8   8   STA $03           ; Store phase offset $02.
04:B0DB   8   8   LDA #$42
04:B0DD   8   8   STA $16           ; Select assembly $42.
04:B0DF   8   8   STA $30           ; Set the weapon gate on setup, after the idle decision tick.
04:B0E1   8   8   LDA #$01
04:B0E3   8   8   STA $35           ; Write 1 to the hurt timer before the common decrement.
04:B0E5   8   8   REP #$20          ; Widen A for both transform parameters.
04:B0E7  16   8   LDA #$0100
04:B0EA  16   8   STA $37           ; Initialize one scale to $0100.
04:B0EC  16   8   STA $3A           ; Initialize the other scale to $0100.
04:B0EE  16   8   SEP #$20          ; Use byte selectors again.
04:B0F0   8   8   LDA #$00
04:B0F2   8   8   LDX $1F55
04:B0F5   8   8   BEQ $04:B0F8      ; A present tail keeps selector 0. A missing tail selects 1.
04:B0F7   8   8   INC A
04:B0F8   8   8   JSL $08C690       ; Start the chosen transform animation.
04:B0FC   8   8   JSR $B42C         ; Update the linked actor flags.
04:B0FF   8   8   JSR $B740         ; Submit the transform and continue directly into the delay.
```

### 04:B102

Teleport setup and later delay calls share the countdown.

```asm
; Source    M   X   Instruction       Interpretation
04:B102   8   8   DEC $34           ; The first of the 30 decrements happens on the setup call.
04:B104   8   8   BNE $04:B110      ; While delay remains, leave phase $02 installed.
04:B106   8   8   LDA #$04
04:B108   8   8   STA $03           ; On expiry select phase $04 for the following action dispatch.
04:B10A   8   8   LDA #$71
04:B10C   8   8   JSL $00851E       ; Submit the transition request.
04:B110   8   8   RTS
```

### 04:B1CE

Common role retirement.

```asm
; Source    M   X   Instruction       Interpretation
04:B1CE   8   8   JML $00DB5C       ; Transfer to the same retirement helper reached on failed admission.
```

### 04:B1D2

Defeat sequence gate.

```asm
; Source    M   X   Instruction       Interpretation
04:B1D2   8   8   LDA $33           ; After defeat clears +$33, its sign bit controls completion.
04:B1D4   8   8   BMI $04:B1DA      ; A negative byte advances to stage routing.
04:B1D6   8   8   JML $2ABFCB       ; Transfer to the external defeat sequence while bit 7 is clear.
```

### 04:B1DA

Separate ordinary completion from rematch completion.

```asm
; Source    M   X   Instruction       Interpretation
04:B1DA   8   8   LDA $1FAD
04:B1DD   8   8   CMP #$0C
04:B1DF   8   8   BEQ $04:B1ED      ; Stage $0C branches to the rematch handler.
04:B1E1   8   8   INC $1F36         ; Increment the ordinary completion counter.
04:B1E4   8   8   LDA #$40
04:B1E6   8   8   STA $1FC7         ; Store $40 to $1FC7, replacing the full byte.
04:B1E9   8   8   JML $00DB5C       ; Finish by retiring the actor.
```

### 04:B1ED

Rematch completion.

```asm
; Source    M   X   Instruction       Interpretation
04:B1ED   8   8   JSL $08E2F1       ; Call the shared rematch helper.
04:B1F1   8   8   LDA #$10
04:B1F3   8   8   TSB $1FD9         ; Set $1FD9 bit 4 without overwriting unrelated bits.
04:B1F6   8   8   JML $00DB5C       ; Retire through the common helper.
```

### 04:B1FA

Linked tail lifetime dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:B1FA   8   8   LDX $01           ; Read the role's own +$01 lifetime offset.
04:B1FC   8   8   JMP ($B1FF,X)     ; Index the three-word table in bank $04. Offset $04 rejoins the same retirement helper as the body.
```

### 04:B224

Pull lifetime dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:B224   8   8   LDX $01           ; Read the role's own +$01 lifetime offset.
04:B226   8   8   JMP ($B229,X)     ; Index the three-word table in bank $04. Offset $04 rejoins the same retirement helper as the body.
```

### 04:B28E

Throw lifetime dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:B28E   8   8   LDX $01           ; Read the role's own +$01 lifetime offset.
04:B290   8   8   JMP ($B293,X)     ; Index the three-word table in bank $04. Offset $04 rejoins the same retirement helper as the body.
```

### 04:B352

Relay a body animation selection to the linked actor and local animation engine.

```asm
; Source    M   X   Instruction       Interpretation
04:B352   8   8   REP #$10          ; Widen indices only.
04:B354   8  16   LDX $0C           ; Load a 16-bit linked actor base from +$0C.
04:B356   8  16   ORA #$80          ; Raise the pending bit in the animation selector.
04:B358   8  16   STA $0010,X       ; Write to the linked slot at +$10.
04:B35B   8  16   SEP #$10          ; Restore byte indices.
04:B35D   8   8   AND #$7F          ; Remove the pending bit for the local animation request.
04:B35F   8   8   JSL $08C690       ; Start the body's animation.
04:B363   8   8   RTS
```

### 04:B379

Align the linked actor before weapon evaluation.

```asm
; Source    M   X   Instruction       Interpretation
04:B379   8   8   REP #$30          ; Widen A and indices.
04:B37B  16  16   LDX $0C           ; Load the linked slot base.
04:B37D  16  16   JSL $08E2D4       ; Pass the body and linked slot to the synchronization helper.
04:B381  16  16   SEP #$20          ; Restore byte A while retaining the word index.
04:B383   8  16   LDA $11
04:B385   8  16   AND #$3F
04:B387   8  16   ORA $33           ; Merge orientation bits into the low six attribute bits.
04:B389   8  16   STA $0011,X       ; Store the merged attributes at +$11 of the linked slot.
04:B38C   8  16   SEP #$10          ; Restore byte indices.
04:B38E   8   8   RTS
```

### 04:B38F

Commit the new action for a later dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:B38F   8   8   STA $02           ; Store the chosen byte offset into +$02.
04:B391   8   8   STZ $03           ; Restart the next action at phase zero.
04:B393   8   8   RTS               ; Return to the caller without recursively dispatching the new action.
```

### 04:B48D

Decrement the hurt timer on the same update as its writer.

```asm
; Source    M   X   Instruction       Interpretation
04:B48D   8   8   LDA $35
04:B48F   8   8   BEQ $04:B4B0      ; A zero timer returns without a decrement.
04:B491   8   8   LDA $7F8348
04:B495   8   8   STA $11           ; Restore saved attributes before applying the flash.
04:B497   8   8   LDA $09CC
04:B49A   8   8   LSR A
04:B49B   8   8   LSR A
04:B49C   8   8   BCC $04:B4A2      ; The two shifts put bit 1 of $09CC in carry. A clear bit skips the mask.
04:B49E   8   8   LDA #$0E
04:B4A0   8   8   TRB $11           ; Clear the palette selection bits for this flash step.
04:B4A2   8   8   DEC $35           ; Decrement even on a hit or teleport setup update.
04:B4A4   8   8   BNE $04:B4B0      ; Keep the current hit row when time remains.
04:B4A6   8   8   LDA $7F8348
04:B4AA   8   8   STA $11           ; Restore the saved attributes on expiry.
04:B4AC   8   8   LDA #$06
04:B4AE   8   8   STA $28           ; Restore row 6.
04:B4B0   8   8   RTS
```

### 04:B70B

Consume the pending cleanup flag on a tail break.

```asm
; Source    M   X   Instruction       Interpretation
04:B70B   8   8   LDA #$01
04:B70D   8   8   TRB $36           ; Clear bit 0 of +$36 while preserving its other bits.
04:B70F   8   8   JSL $08DC3C       ; Invoke the common cleanup helper only after clearing the flag.
04:B713   8   8   RTS
```

### 08:CB42

Derive the random byte returned to the attack selector.

```asm
; Source    M   X   Instruction       Interpretation
08:CB42   8   8   PHP               ; Save the entry flags, including M and X.
08:CB43   8   8   REP #$20          ; Use a 16-bit accumulator for the seed.
08:CB45  16   8   LDA $09D6
08:CB48  16   8   ASL A
08:CB49  16   8   CLC
08:CB4A  16   8   ADC $09D6         ; Add the original word to its doubled value with carry cleared, taking the low 16 bits of three times the seed.
08:CB4D  16   8   XBA               ; Move the product's high byte into the low accumulator.
08:CB4E  16   8   SEP #$20
08:CB50   8   8   STA $09D7         ; Store this byte as the new seed high byte.
08:CB53   8   8   CLC
08:CB54   8   8   ADC $09D6         ; Add the original low byte with no carry-in using byte arithmetic.
08:CB57   8   8   STA $09D6         ; The new low byte remains in A for the caller.
08:CB5A   8   8   PLP               ; Restore the caller's flags after updating the two bytes.
```

### 08:CB5B

Return after restoring the caller's widths.

```asm
; Source    M   X   Instruction       Interpretation
08:CB5B   8   8   RTL               ; At this call site both A and the indices are byte-sized.
```

### 08:E2DF

Return the rematch comparison flags to the role.

```asm
; Source    M   X   Instruction       Interpretation
08:E2DF   8   8   LDA $1FAD         ; Read stage ID.
08:E2E2   8   8   CMP #$0C          ; Z is set exactly for stage $0C.
08:E2E4   8   8   RTL
```

### 08:E2E5

Conditionally set the weapon gate and return to the action dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
08:E2E5   8   8   LDA $09FF         ; Load player HP.
08:E2E8   8   8   AND #$7F          ; Mask off bit 7.
08:E2EA   8   8   BNE $08:E2F0      ; Return immediately on nonzero HP, preserving the previous gate value.
08:E2EC   8   8   LDA #$01
08:E2EE   8   8   STA $30           ; With zero HP set the current actor gate to 1. Execution returns to the same action lookup.
08:E2F0   8   8   RTL
```

## Sources

- `docs/bosses/review/X2-MagnaCentipede.md`
- `docs/bosses/review/magna-centipede/Timing.md`
- `docs/bosses/X2.md`
- `MegaEDXCore/Research/mmx2-magna-centipede.json`
- `XSharp.Bosses.X2/Controllers/MagnaCentipedeControl.cs`
- `XSharp.Tests/X2MagnaCentipedeControlTests.cs`

## Open questions

- The dispatch sites rely on valid role, state and phase values. There are no local bounds checks and this review does not establish that every listed target is reached during a fight.
- XSharp's input and random callbacks must preserve the order of the terrain, weapon and contact passes. No live input trace, linked-actor scheduling, frame parity or full random stream was tested.
- Low-bank addresses represent the $00/$80 LoROM mirror of the event scheduler. The table load at $04:ADE8 is absolute indexed. Startup sets DBR to $06 but the complete data-bank history through every caller was not traced.
- The words for the remaining role and phase handlers are verified dispatch destinations. Their movement, drawing and spawning code is only reviewed where a block is explicitly included here.

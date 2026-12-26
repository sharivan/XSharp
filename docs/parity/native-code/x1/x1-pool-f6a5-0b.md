# X1 — Ordinary Storm Tornado growth, travel and two additional weapon relays

X1 USA 1.0. The pause menu maps cursor five to selection $0A. Its ordinary actor is $0B, with a one-shot ownership limit and $0100 energy debit. Request four adds $0100 and nine actor IDs, producing $14 in a different controller. The $0B, $0F and $18 directory words route through distinct bank $80 relays to $83:9550. Their common handler never reads the selector, although a receiver subsequently uses the original ID as its damage column. Initialization places the origin 16 pixels along the player facing direction. Numbering subsequent active updates from one, the contact index after each step is min(floor(step / 8), 7). The stationary sequence reaches $87 after step 64. Step 65 observes that sign before advancing, so travel begins on step 66, or call 67 including initialization. The origin then moves eight pixels horizontally per active update. Class-zero submission is offered on even $0B9C values only. Every surviving update can schedule retirement from the separate camera bounds. An outside origin stores phase four and the next nested dispatch decrements ownership and clears the record. The common service after the state call still runs.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon at $1228 + $40 times slot | +$00 | 1 | Activation byte. The allocator tests a word, the scheduler checks this byte and release clears the pair. | `81:93E8`, `82:8343`, `80:D3FB`, `83:95C5`, `82:83A5` |
| Weapon at $1228 + $40 times slot | +$01 | 1 | Even state byte. Zero initializes, two updates and four, six or eight restore before updating. | `83:9550`, `83:9565`, `83:95B4`, `82:83A5` |
| Weapon at $1228 + $40 times slot | +$02 | 1 | Nested offset. Zero is stationary, two moves and four erases on the next dispatch. | `83:95B8`, `83:95C0`, `83:9601`, `83:95DA`, `83:95DC`, `82:83A7` |
| Weapon at $1228 + $40 times slot | +$03 | 1 | One-time sequence latch per nested phase. | `83:95BC`, `83:95ED`, `83:95F1`, `83:9603`, `83:960A`, `83:960E`, `83:95E0` |
| Weapon at $1228 + $40 times slot | +$04 | 1 | Fractional X participates in horizontal addition. Initialization copies only the integer word. | `82:8241`, `82:8245`, `83:958F` |
| Weapon at $1228 + $40 times slot | +$05 | 2 | Integer X, initially player X plus or minus 16. Motion then changes it by eight per admitted travel update. | `83:958F`, `82:8251`, `82:8259`, `83:963D`, `82:8092`, `84:9C21` |
| Weapon at $1228 + $40 times slot | +$08 | 2 | Integer Y copied at startup. Neither active phase applies vertical motion. | `83:95A0`, `83:964C`, `82:80A1`, `84:9C27` |
| Weapon at $1228 + $40 times slot | +$0A | 1 | Weapon actor selector. All three aliases enter this handler, but hit response can still index this byte. | `81:952C`, `80:D449`, `84:9E15` |
| Weapon at $1228 + $40 times slot | +$0B | 1 | The primary player path clears the variant on activation. | `81:93EB` |
| Weapon at $1228 + $40 times slot | +$0E | 1 | Queue state, distinct from collision eligibility. An outside submission clears it. | `80:D447`, `82:80B1`, `82:80DD`, `82:83A9` |
| Weapon at $1228 + $40 times slot | +$0F | 1 | Sequence marker. The sign schedules travel and the low nibble selects a four-byte contact descriptor. | `83:95FB`, `83:962B`, `84:8EFD`, `84:8F44` |
| Weapon at $1228 + $40 times slot | +$10 | 1 | Resource index $FF. A word BIT across this byte and +$11 reads direction through overflow. | `83:9569`, `83:9585`, `83:9594`, `84:8FE8` |
| Weapon at $1228 + $40 times slot | +$11 | 1 | Flags inherit player bits four to six and include six. Bit six chooses launch side, speed sign and offset mirroring. | `83:957E`, `83:9585`, `83:9594`, `84:9C39` |
| Weapon at $1228 + $40 times slot | +$12 | 1 | Submission class zero routes to the pointer queue at $0960. | `83:9571`, `82:80E1` |
| Weapon at $1228 + $40 times slot | +$13 | 1 | Sequence countdown decremented before zero is checked. | `84:8EEE`, `84:8F3E` |
| Weapon at $1228 + $40 times slot | +$14 | 2 | Current control-record address, advanced in three-byte steps or by a signed relative loop. | `84:8EF8`, `84:8F01`, `84:8F03`, `84:8F38` |
| Weapon at $1228 + $40 times slot | +$16 | 1 | Sequence family $87. Its three-byte directory entry supplies a bank and base. | `83:95AB`, `84:8F0E` |
| Weapon at $1228 + $40 times slot | +$17 | 1 | One-shot high bit and lower request index. Each control-record load rearms the bit. | `83:95AF`, `84:8F49`, `84:8F4D`, `84:8FDA`, `84:8FE0` |
| Weapon at $1228 + $40 times slot | +$18 | 1 | Companion request parameter initialized to two. | `83:956D` |
| Weapon at $1228 + $40 times slot | +$1A | 2 | Signed 8.8 horizontal increment, $0800 or $F800. It is unused until the travel phase. | `83:959B`, `82:8243`, `82:8249` |
| Weapon at $1228 + $40 times slot | +$20 | 2 | Contact descriptor in bank $86 built after the sequence has advanced. The receiver reads this pointer from the weapon. | `83:9635`, `84:9C16`, `84:9C44` |
| Weapon at $1228 + $40 times slot | +$22 | 2 | Old integer X in ordinary processing, skipped in the restricted entry. | `80:D43D` |
| Weapon at $1228 + $40 times slot | +$24 | 2 | Old integer Y in ordinary processing. | `80:D441` |
| Weapon at $1228 + $40 times slot | +$2C | 2 | Auxiliary word cleared during retirement. Its local use is unresolved. | `82:83AB` |
| Weapon at $1228 + $40 times slot | +$30 | 1 | Contact suppression. Initialization sets two, the first stationary step or recovery clears it and removal increments it. | `83:956F`, `83:95BE`, `83:95F3`, `83:961F`, `84:9B5F` |
| Weapon at $1228 + $40 times slot | +$31 | 2 | Relative table base $AE67 for the bank $85 request lookup. | `83:95A5`, `84:8FFE`, `84:9000` |
| Weapon at $1228 + $40 times slot | +$38 | 1 | Saved action offset, including a deferred removal request. | `83:9573`, `83:95B6`, `83:95DE` |
| Weapon at $1228 + $40 times slot | +$39 | 1 | Saved local latch accompanies the action offset. | `83:9575`, `83:95BA`, `83:95E2` |
| Player at $0BA8 | +$05 | 2 | Player integer X at $0BAD supplies the initial origin. | `83:958C` |
| Player at $0BA8 | +$08 | 2 | Player integer Y at $0BB0 supplies the initial origin. | `83:959D` |
| Player at $0BA8 | +$11 | 1 | Player flags at $0BB9 seed the weapon direction. | `83:9577` |
| Player at $0BA8 | +$33 | 1 | Even selected weapon byte at $0BDB. Menu index five selects $0A. | `80:CE50`, `81:9A17`, `81:9A21`, `81:94CE`, `81:94D4`, `81:951A` |
| Player at $0BA8 | +$34 | 1 | High byte also consumed by the wide index load used for the energy lookup. | `81:94D4` |
| Player at $0BA8 | +$35 | 1 | Active player weapon count at $0BDD. Cleared on a menu switch, increased at activation and decreased on release. | `80:CE78`, `81:93AB`, `81:93E6`, `83:9621` |
| Player at $0BA8 | +$3D | 1 | Final activation gate after actor selection and expenditure. | `81:93E2` |
| Player at $0BA8 | +$59 | 1 | Request byte. Four selects the additional debit and charged actor adjustment. | `81:94A5`, `81:94F3`, `81:93E0`, `81:9428` |
| Player at $0BA8 | +$67 | 1 | Concurrent ownership limit at $0C0F, one for selection five. | `80:CE75`, `81:9A46`, `81:93AD` |
| Player at $0BA8 | +$7D | 1 | Charged-ownership gate on higher requests. | `81:94AD` |
| Low WRAM | +$04 | 2 | Temporary actor adjustment in the player mapping routine only. | `81:94F0`, `81:9515`, `81:9529` |
| Low WRAM | +$E8 | 1 | Class-zero queue occupancy, maximum 32. | `82:810B`, `82:811C` |
| Low WRAM | +$960 | 64 | Class-zero queue of up to 32 short addresses. | `82:8117` |
| Low WRAM | +$B9C | 1 | Parity byte. Odd updates skip submission without skipping motion or lifetime. | `83:95C9` |
| Low WRAM | +$1E4D | 2 | Camera X used with different margins for submission and retirement. | `82:8094`, `83:963F` |
| Low WRAM | +$1E50 | 2 | Camera Y for the two independent comparisons. | `82:80A3`, `83:964E` |
| Low WRAM | +$1F0D | 1 | Player shot marker holds the candidate actor plus one. | `81:93B1`, `81:93CC` |
| Low WRAM | +$1F1D | 1 | Hit actor identity, preserved across the common response lookup. | `84:9E35` |
| Low WRAM | +$1F1E | 2 | Pointer to the first overlapping player weapon record. | `84:9E12` |
| Low WRAM | +$1F8F | 2 | Storm Tornado inventory at $1F85 plus $0A. High flags are restored after each debit. | `81:94D6`, `81:94ED`, `81:94FD`, `81:950F` |
| Weapon at $1228 + $40 times slot | +$3C | 1 | Primary player pose tag, written conditionally after successful activation. | `81:941E` |
| Sequence directory at $AF:DA71 | +$00 | 4 | The first two words are offsets +$0004 and +$0069 from the same base. They select stationary and travel control records at $AF:DA75 and $AF:DADA. | `84:8F34`, `84:8F36` |
| Three-byte sequence control record | +$00 | 1 | Countdown duration. Each reviewed record holds two active sequence updates. | `84:8F3C`, `84:8F3E` |
| Three-byte sequence control record | +$01 | 1 | Low nibble selects contact geometry. The final $87 marker at $AF:DAD5 schedules the transition before advancing again. | `84:8F42`, `84:8F44`, `83:95FB`, `83:962B` |
| Three-byte sequence control record | +$02 | 1 | Request selector consumed by the common post-state service. | `84:8F47`, `84:8F49` |
| Contact descriptor at $86:BF14 + 4 times marker index | +$00 | 1 | Signed center X offsets for indices zero through seven are -5, -9, -17, -25, -33, -41, -50 and -56. Direction bit six reverses them. | `84:9C66`, `84:9C71`, `84:9C74`, `84:9C78` |
| Contact descriptor at $86:BF14 + 4 times marker index | +$01 | 1 | Signed Y center offset. All eight selected entries use zero. | `84:9CBC`, `84:9CC7` |
| Contact descriptor at $86:BF14 + 4 times marker index | +$02 | 1 | Horizontal half widths grow through 22, 27, 33, 42, 50, 58, 67 and 72 pixels. | `84:9C52`, `84:9CAB` |
| Contact descriptor at $86:BF14 + 4 times marker index | +$03 | 1 | Vertical half height remains 18 for all eight observed indices. | `84:9C5D`, `84:9CF2` |
| Receiver at D | +$20 | 2 | Separate receiver descriptor, also required for overlap. | `84:9C0F`, `84:9C47` |
| Receiver at D | +$28 | 1 | Receiver response class, doubled to index row offsets before adding the weapon actor byte. | `84:9E1E`, `84:9E23`, `84:9E25` |
| Receiver at D | +$30 | 1 | The receiver also has to admit the contact scan before any weapon can qualify. | `84:9B4D`, `84:9B4F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D400` | `39 D4` | `80` | `80:D439` | `80:D3FF` | Normal update with a coordinate backup. |
| `80:D41F` | `43 D4` | `80` | `80:D443` | `80:D41E` | Restricted update with no coordinate backup. |
| `80:D428` | `B4 80 82` | encoded | `82:80B4` | `80:D427` | Offer a previously queued weapon to the standard visibility test. |
| `80:F6BB` | `18 F7` | `80` | `80:F718` | `80:D44D` | Little-endian bank $80 bridge address for this selector. |
| `80:F719` | `50 95 83` | encoded | `83:9550` | `80:F718` | Three-byte handler address, including its program bank. |
| `80:F6C3` | `2C F7` | `80` | `80:F72C` | `80:D44D` | Little-endian bank $80 bridge address for this selector. |
| `80:F72D` | `50 95 83` | encoded | `83:9550` | `80:F72C` | Three-byte handler address, including its program bank. |
| `80:F6D5` | `59 F7` | `80` | `80:F759` | `80:D44D` | Little-endian bank $80 bridge address for this selector. |
| `80:F75A` | `50 95 83` | encoded | `83:9550` | `80:F759` | Three-byte handler address, including its program bank. |
| `83:9556` | `CA 8F 84` | encoded | `84:8FCA` | `83:9555` | Tail call to the request service gated by the sign of +$17. |
| `83:9559` | `63 95` | `83` | `83:9563` | `83:9552` | First entry initializes the record. |
| `83:955B` | `C0 95` | `83` | `83:95C0` | `83:9552` | Ordinary update bypasses state restoration. |
| `83:955D` | `B2 95` | `83` | `83:95B2` | `83:9552` | Restore phase and latch, then update. |
| `83:955F` | `B2 95` | `83` | `83:95B2` | `83:9552` | Second recovery alias shares the restoration entry. |
| `83:9561` | `B2 95` | `83` | `83:95B2` | `83:9552` | Third recovery alias has the same target. |
| `83:95E7` | `ED 95` | `83` | `83:95ED` | `83:95C2` | Stationary phase. |
| `83:95E9` | `0A 96` | `83` | `83:960A` | `83:95C2` | Horizontal phase. |
| `83:95EB` | `1F 96` | `83` | `83:961F` | `83:95C2` | Retirement phase. |
| `83:95D0` | `8F 80 82` | encoded | `82:808F` | `83:95CF` | Even-step submission check. |
| `83:95D4` | `3A 96` | `83` | `83:963A` | `83:95D3` | Every surviving update tests lifetime. |
| `83:95E5` | `29 96` | `83` | `83:9629` | `83:95E4` | Build the descriptor after the snapshot. |
| `83:95F8` | `07 8F 84` | encoded | `84:8F07` | `83:95F7` | Start stationary sequence. |
| `83:9606` | `EA 8E 84` | encoded | `84:8EEA` | `83:9605` | Advance stationary sequence. |
| `83:9613` | `07 8F 84` | encoded | `84:8F07` | `83:9612` | Start travel sequence. |
| `83:9617` | `3E 82 82` | encoded | `82:823E` | `83:9616` | Signed horizontal motion. |
| `83:961B` | `EA 8E 84` | encoded | `84:8EEA` | `83:961A` | Advance travel sequence. |
| `83:9625` | `A3 83 82` | encoded | `82:83A3` | `83:9624` | Free the weapon slot. |
| `82:80EA` | `0B 81` | `82` | `82:810B` | `82:80E7` | Class zero is selected for an initialized weapon. |
| `83:95A3` | `67 AE` | `85` | `85:AE67` | `83:95A2` | The immediate word is the bank $85 relative table base used via +$31 at $84:8FFE. |
| `84:8FF0` | `00 80 7F` | encoded | `7F:8000` | `84:8FEF` | Long base of the RAM resource word table. |
| `84:8F1D` | `00 A0 AF` | encoded | `AF:A000` | `84:8F1C` | Three-byte control directory, address component. |
| `84:8F25` | `02 A0 AF` | encoded | `AF:A002` | `84:8F24` | Three-byte control directory, bank component. |
| `81:93C1` | `3E 83 82` | encoded | `82:833E` | `81:93C0` | Search the player weapon pool. |
| `81:93C7` | `A5 94` | `81` | `81:94A5` | `81:93C6` | Select an actor and debit energy before activation. |
| `81:93D0` | `FA 9F` | `81` | `81:9FFA` | `81:93CF` | Player cue control. |
| `81:93DD` | `CD 88 80` | encoded | `80:88CD` | `81:93DC` | Conditional stop request. |
| `81:93EF` | `3D 9D` | `81` | `81:9D3D` | `81:93EE` | Optional secondary weapon action. |
| `81:94BA` | `76 BA` | `86` | `86:BA76` | `81:94B9` | Provisional request mapping. |
| `81:94E3` | `92 BA` | `86` | `86:BA92` | `81:94E2` | Base energy costs indexed by the selection byte. |
| `81:9505` | `A4 BA` | `86` | `86:BAA4` | `81:9504` | Additional charged energy costs. |
| `83:9633` | `14 BF` | `86` | `86:BF14` | `83:9632` | Base added to the scaled marker nibble for the contact descriptor, using the ordinary bank $86 mapping. |
| `82:8118` | `60 09` | `7E` | `7E:0960` | `82:8117` | Low WRAM mirror of the class-zero word array. |
| `80:CE73` | `B8 BA` | `86` | `86:BAB8` | `80:CE72` | Per-weapon simultaneous ownership limits indexed by cursor. |
| `81:9A44` | `B8 BA` | `86` | `86:BAB8` | `81:9A43` | Same per-weapon limit table as in pause selection. |
| `84:9B65` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B64` | Test two short contact pointers. |
| `84:9B6B` | `10 9E` | `84` | `84:9E10` | `84:9B6A` | Transfer the first overlap to the hit routine. |
| `84:9E26` | `37 EF` | `86` | `86:EF37` | `84:9E25` | Base for the receiver-class row offsets under DBR $86. |
| `84:9E41` | `37 EF` | `86` | `86:EF37` | `84:9E40` | The same base supplies the response byte at row offset plus actor ID. |
| `81:93F8` | `1F BB` | `86` | `86:BB1F` | `81:93F7` | Shot-marker lookup controlling the player pose transition. |
| `81:9411` | `07 8F 84` | encoded | `84:8F07` | `81:9410` | Start the dependent player sequence. |
| `AF:A195` | `71 DA AF` | encoded | `AF:DA71` | `84:8F1C` | Family $87 uses this three-byte control directory entry. Its first two relative words add $0004 and $0069 to the base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D3F3

Eight player weapon records in the ordinary pass

```asm
; Source    M   X   Instruction       Interpretation
80:D3F3   8   8   REP #$20
80:D3F5  16   8   LDA #$1228        ; First direct page is $1228.
80:D3F8  16   8   TCD
80:D3F9  16   8   SEP #$30
80:D3FB   8   8   LDA $00
80:D3FD   8   8   BEQ $80:D402      ; An empty status bypasses the handler.
80:D3FF   8   8   JSR $D439         ; Save both integer coordinates before ordinary dispatch.
80:D402   8   8   REP #$21
80:D404  16   8   TDC
80:D405  16   8   ADC #$0040        ; Advance by $40 bytes.
80:D408  16   8   CMP #$1428        ; Stop before $1428, the next pool.
80:D40B  16   8   BCC $80:D3F8
80:D40D  16   8   SEP #$30
80:D40F   8   8   RTS
```

### 80:D410

Restricted pass enters beyond the coordinate copies

```asm
; Source    M   X   Instruction       Interpretation
80:D410   8   8   REP #$20
80:D412  16   8   LDA #$1228
80:D415  16   8   TCD
80:D416  16   8   SEP #$30
80:D418   8   8   LDA $00
80:D41A   8   8   BEQ $80:D42B      ; Skip a free record.
80:D41C   8   8   BPL $80:D423      ; Positive status can only be queued again here.
80:D41E   8   8   JSR $D443         ; Negative status enters after the ordinary coordinate backup.
80:D421   8   8   BRA $80:D42B
```

### 80:D423

Submission and iteration in restricted mode

```asm
; Source    M   X   Instruction       Interpretation
80:D423   8   8   LDA $0E
80:D425   8   8   BPL $80:D42B      ; A previously clear queue bit bypasses visibility work.
80:D427   8   8   JSL $8280B4       ; Recheck a visible record through the standard bounds helper.
80:D42B   8   8   REP #$21
80:D42D  16   8   TDC
80:D42E  16   8   ADC #$0040        ; Advance through the same eight records.
80:D431  16   8   CMP #$1428
80:D434  16   8   BCC $80:D415
80:D436  16   8   SEP #$30
80:D438   8   8   RTS
```

### 80:D439

Ordinary pass takes a position snapshot

```asm
; Source    M   X   Instruction       Interpretation
80:D439   8   8   REP #$20
80:D43B  16   8   LDA $05
80:D43D  16   8   STA $22           ; Remember X before the update.
80:D43F  16   8   LDA $08
80:D441  16   8   STA $24           ; Remember Y before the update.
```

### 80:D443

Common bank $80 word dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:D443   8   8   SEP #$20
80:D445   8   8   LDA #$80
80:D447   8   8   TRB $0E           ; Clear only the queue flag.
80:D449   8   8   LDA $0A           ; Read the player weapon selector.
80:D44B   8   8   ASL A             ; Double it for a bank-local word table.
80:D44C   8   8   TAX
80:D44D   8   8   JMP ($F6A5,X)     ; All three observed relays return directly through the caller of this jump.
```

### 80:F718

Pool F6A5 selector $0B

```asm
; Source    M   X   Instruction       Interpretation
80:F718   8   8   JSL $839550       ; Long call to the assigned handler preserves this relay as the short return site.
80:F71C   8   8   RTS               ; Return from the bank $80 dispatcher call.
```

### 80:F72C

Pool F6A5 selector $0F

```asm
; Source    M   X   Instruction       Interpretation
80:F72C   8   8   JSL $839550       ; Long call to the assigned handler preserves this relay as the short return site.
80:F730   8   8   RTS               ; Return from the bank $80 dispatcher call.
```

### 80:F759

Pool F6A5 selector $18

```asm
; Source    M   X   Instruction       Interpretation
80:F759   8   8   JSL $839550       ; Long call to the assigned handler preserves this relay as the short return site.
80:F75D   8   8   RTS               ; Return from the bank $80 dispatcher call.
```

### 83:9550

Three pool selectors share this state dispatch

```asm
; Source    M   X   Instruction       Interpretation
83:9550   8   8   LDX $01           ; Use the direct-page state as an even byte offset. No pool selector is read in this handler.
83:9552   8   8   JSR ($9559,X)     ; Five words encode three distinct entry points.
```

### 83:9555

Run the common post-state service even after release

```asm
; Source    M   X   Instruction       Interpretation
83:9555   8   8   JML $848FCA       ; The direct-page state handler returns here, including after the status has been cleared.
```

### 83:9563

Initialization sets state, local flags and saved phase bytes

```asm
; Source    M   X   Instruction       Interpretation
83:9563   8   8   LDA #$02
83:9565   8   8   STA $01           ; The next call uses state two.
83:9567   8   8   LDA #$FF
83:9569   8   8   STA $10           ; Set the resource index to $FF.
83:956B   8   8   LDA #$02
83:956D   8   8   STA $18           ; Set the local parameter to two.
83:956F   8   8   STA $30           ; The companion byte starts at two.
83:9571   8   8   STZ $12           ; Set the queue class to zero.
83:9573   8   8   STZ $38           ; The saved phase and latch are cleared, while +$02 and +$03 are not written here.
83:9575   8   8   STZ $39
83:9577   8   8   LDA $0BB9
83:957A   8   8   AND #$70          ; Keep only player flag bits four through six.
83:957C   8   8   ORA #$06
83:957E   8   8   STA $11           ; OR six into those flags for this weapon.
```

### 83:9580

Direction gives a 16-pixel displacement and a signed eight-pixel step

```asm
; Source    M   X   Instruction       Interpretation
83:9580   8   8   REP #$21          ; Use a word accumulator and clear carry before adding the displacement.
83:9582  16   8   LDA #$0010
83:9585  16   8   BIT $10           ; Word BIT at +$10 puts bit six of +$11 in overflow.
83:9587  16   8   BVS $83:958C      ; Set means keep +16. Clear means load -16.
83:9589  16   8   LDA #$FFF0
83:958C  16   8   ADC $0BAD         ; Offset the player X word.
83:958F  16   8   STA $05
83:9591  16   8   LDA #$0800
83:9594  16   8   BIT $10           ; Test the same high-byte direction bit again.
83:9596  16   8   BVS $83:959B
83:9598  16   8   LDA #$F800
83:959B  16   8   STA $1A           ; Store +$0800 or -$0800 in signed 8.8 format.
83:959D  16   8   LDA $0BB0
83:95A0  16   8   STA $08           ; Copy the player integer Y without a vertical step.
83:95A2  16   8   LDA #$AE67
83:95A5  16   8   STA $31           ; Store the base later used for a relative lookup.
```

### 83:95A7

Request the initial resource and leave motion for later

```asm
; Source    M   X   Instruction       Interpretation
83:95A7  16   8   SEP #$20
83:95A9   8   8   LDA #$87
83:95AB   8   8   STA $16           ; Store the sequence family.
83:95AD   8   8   LDA #$80
83:95AF   8   8   STA $17           ; The high bit requests the shared service immediately after this return.
83:95B1   8   8   RTS
```

### 83:95B2

States four, six and eight resume the last saved update

```asm
; Source    M   X   Instruction       Interpretation
83:95B2   8   8   LDA #$02
83:95B4   8   8   STA $01           ; Return to normal outer state two.
83:95B6   8   8   LDA $38
83:95B8   8   8   STA $02           ; Restore the action offset.
83:95BA   8   8   LDA $39
83:95BC   8   8   STA $03           ; Restore its latch.
83:95BE   8   8   STZ $30           ; Clear the companion byte and fall through to the update within this call.
```

### 83:95C0

Nested phase table

```asm
; Source    M   X   Instruction       Interpretation
83:95C0   8   8   LDX $02           ; The nested state is already a byte offset.
83:95C2   8   8   JSR ($95E7,X)     ; Zero starts the sequence, two advances horizontally, four removes.
```

### 83:95C5

Check submission parity separately from the lifetime bounds

```asm
; Source    M   X   Instruction       Interpretation
83:95C5   8   8   LDA $00
83:95C7   8   8   BEQ $83:95B1      ; An erased record exits through the initialization RTS before the parity check.
83:95C9   8   8   LDA $0B9C
83:95CC   8   8   LSR A
83:95CD   8   8   BCS $83:95D3      ; Odd frame values skip submission only.
83:95CF   8   8   JSL $82808F       ; Even frames test the wider submission rectangle.
83:95D3   8   8   JSR $963A         ; Every surviving update tests a distinct lifetime rectangle.
83:95D6   8   8   BCC $83:95DC      ; Carry clear keeps the phase selected by the nested handler.
83:95D8   8   8   LDA #$04
83:95DA   8   8   STA $02           ; Out of bounds selects four. Actual retirement occurs at the next nested dispatch.
83:95DC   8   8   LDA $02
83:95DE   8   8   STA $38           ; Snapshot the resulting phase, including pending retirement.
83:95E0   8   8   LDA $03
83:95E2   8   8   STA $39           ; Save the latch beside it.
83:95E4   8   8   JMP $9629         ; Form a four-byte record address after these writes.
```

### 83:95ED

Stationary script and delayed transition

```asm
; Source    M   X   Instruction       Interpretation
83:95ED   8   8   LDX $03
83:95EF   8   8   BNE $83:95FB      ; Nonzero latch bypasses one-time initialization.
83:95F1   8   8   INC $03           ; Raise the entry latch.
83:95F3   8   8   STZ $30
83:95F5   8   8   LDA #$00
83:95F7   8   8   JSL $848F07       ; Start sequence zero.
83:95FB   8   8   LDA $0F
83:95FD   8   8   BPL $83:9605      ; Test the current marker before advancing.
83:95FF   8   8   LDA #$02
83:9601   8   8   STA $02           ; A negative marker schedules motion for the next update.
83:9603   8   8   STZ $03           ; Reset the latch so the next phase starts sequence one.
83:9605   8   8   JSL $848EEA       ; Advance the old sequence even on the transition update.
83:9609   8   8   RTS
```

### 83:960A

Horizontal travel

```asm
; Source    M   X   Instruction       Interpretation
83:960A   8   8   LDX $03
83:960C   8   8   BNE $83:9616      ; Only the first visit sets up the sequence.
83:960E   8   8   INC $03
83:9610   8   8   LDA #$01
83:9612   8   8   JSL $848F07       ; Use selector one.
83:9616   8   8   JSL $82823E       ; Add the horizontal speed on this same visit.
83:961A   8   8   JSL $848EEA       ; Advance the sequence after movement.
83:961E   8   8   RTS
```

### 83:961F

Deferred retirement

```asm
; Source    M   X   Instruction       Interpretation
83:961F   8   8   INC $30           ; Increment the companion byte.
83:9621   8   8   DEC $0BDD         ; Decrement the player weapon count once. No lower-bound guard occurs here.
83:9624   8   8   JSL $8283A3       ; Clear status and local state. The caller then skips its ordinary postprocessing.
83:9628   8   8   RTS
```

### 83:9629

Form a local descriptor address from the marker low nibble

```asm
; Source    M   X   Instruction       Interpretation
83:9629   8   8   REP #$21
83:962B  16   8   LDA $0F
83:962D  16   8   AND #$000F        ; Discard the sign and high byte.
83:9630  16   8   ASL A
83:9631  16   8   ASL A             ; The two shifts multiply by four.
83:9632  16   8   ADC #$BF14        ; The reachable mathematical range is $BF14..$BF50, stride four.
83:9635  16   8   STA $20           ; Store the 16-bit address in the weapon record. No dereference occurs here.
83:9637  16   8   SEP #$20
83:9639   8   8   RTS
```

### 83:963A

Unsigned lifetime check returns the final comparison in carry

```asm
; Source    M   X   Instruction       Interpretation
83:963A   8   8   REP #$20
83:963C  16   8   SEC
83:963D  16   8   LDA $05
83:963F  16   8   SBC $1E4D         ; Subtract camera X modulo 65536.
83:9642  16   8   CLC
83:9643  16   8   ADC #$0020
83:9646  16   8   CMP #$0140        ; Require unsigned (X - camera X + 32) below 320.
83:9649  16   8   BCS $83:9658      ; An X failure leaves carry set and bypasses Y.
83:964B  16   8   SEC
83:964C  16   8   LDA $08
83:964E  16   8   SBC $1E50         ; Subtract camera Y.
83:9651  16   8   CLC
83:9652  16   8   ADC #$0080
83:9655  16   8   CMP #$01E0        ; Require unsigned (Y - camera Y + 128) below 480.
83:9658  16   8   SEP #$20          ; Restore A8 without changing carry.
83:965A   8   8   RTS
```

### 82:823E

Accumulate signed velocity into 16.8 horizontal position

```asm
; Source    M   X   Instruction       Interpretation
82:823E   8   8   PHP
82:823F   8   8   REP #$21          ; Clear carry and select A16.
82:8241  16   8   LDA $04           ; Load X fraction and integer low byte.
82:8243  16   8   ADC $1A           ; Add signed velocity once.
82:8245  16   8   STA $04
82:8247  16   8   SEP #$20
82:8249   8   8   BIT $1B           ; Inspect its sign without disturbing carry.
82:824B   8   8   BMI $82:8255      ; Negative steps need a high-byte extension of $FF.
82:824D   8   8   LDA $06
82:824F   8   8   ADC #$00          ; Positive steps carry into integer X high.
82:8251   8   8   STA $06
82:8253   8   8   PLP               ; Restore the caller widths and flags.
```

### 82:8254

Nonnegative horizontal return

```asm
; Source    M   X   Instruction       Interpretation
82:8254   8   8   RTL               ; Resume at the script update.
```

### 82:8255

Negative horizontal step

```asm
; Source    M   X   Instruction       Interpretation
82:8255   8   8   LDA $06
82:8257   8   8   ADC #$FF          ; Add the propagated carry to the negative sign extension.
82:8259   8   8   STA $06
82:825B   8   8   PLP               ; Restore the saved status.
```

### 82:825C

Negative horizontal return

```asm
; Source    M   X   Instruction       Interpretation
82:825C   8   8   RTL               ; Resume at the same script update.
```

### 82:808F

Even-frame visibility uses a separate padded rectangle

```asm
; Source    M   X   Instruction       Interpretation
82:808F   8   8   REP #$20
82:8091  16   8   SEC
82:8092  16   8   LDA $05
82:8094  16   8   SBC $1E4D         ; Compute integer X relative to the camera.
82:8097  16   8   CLC
82:8098  16   8   ADC #$0060
82:809B  16   8   CMP #$01C0        ; Submission requires unsigned (X - camera X + 96) below 448.
82:809E  16   8   BCS $82:80AF      ; Outside X clears the queue result.
82:80A0  16   8   SEC
82:80A1  16   8   LDA $08
82:80A3  16   8   SBC $1E50
82:80A6  16   8   CLC
82:80A7  16   8   ADC #$0050
82:80AA  16   8   CMP #$0180        ; Submission also needs unsigned (Y - camera Y + 80) below 384.
82:80AD  16   8   BCC $82:80D9      ; Carry clear enters the common queue path.
82:80AF  16   8   SEP #$20
82:80B1   8   8   STZ $0E           ; Outside leaves zero. The weapon still checks its own lifetime next.
82:80B3   8   8   RTL
```

### 82:80D9

Inside sets a visible result before the queue attempt

```asm
; Source    M   X   Instruction       Interpretation
82:80D9   8   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Write $81 before the queue capacity test.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12           ; The weapon initializes this byte to zero.
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Interpret the class as an even byte displacement.
```

### 82:83A3

Retirement clears selected words only

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Status and outer state clear together.
82:83A7  16   8   STZ $02           ; Nested phase and latch clear together.
82:83A9  16   8   STZ $0E           ; Clear queue and script marker.
82:83AB  16   8   STZ $2C           ; Clear the auxiliary word at +$2C. The remaining payload survives.
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

### 84:8FCA

The common post-state service checks the request flag

```asm
; Source    M   X   Instruction       Interpretation
84:8FCA   8   8   PHP               ; Save caller status.
84:8FCB   8   8   SEP #$30
84:8FCD   8   8   LDA $84A481
84:8FD1   8   8   CMP $849D29
84:8FD5   8   8   BEQ $84:8FDA      ; A matching comparison skips an external counter increment.
84:8FD7   8   8   INC $1F9D
84:8FDA   8   8   LDA $17           ; Test the request flag even when the handler has just released the slot.
84:8FDC   8   8   BPL $84:8FC8      ; Nonnegative values return immediately.
84:8FDE   8   8   AND #$7F
84:8FE0   8   8   STA $17           ; Clear the one-shot bit before lookup.
```

### 84:8FC8

No pending post-state request

```asm
; Source    M   X   Instruction       Interpretation
84:8FC8   8   8   PLP               ; Restore saved widths and flags.
```

### 84:8FC9

No-request return

```asm
; Source    M   X   Instruction       Interpretation
84:8FC9   8   8   RTL               ; Return to the selected bank $80 bridge.
```

### 84:8FE2

Consume the request using two independent indices

```asm
; Source    M   X   Instruction       Interpretation
84:8FE2   8   8   PEA $8685         ; Stage banks $85 and $86 on the stack.
84:8FE5   8   8   PLB               ; Pop $85 into DBR for the relative lookup.
84:8FE6   8   8   REP #$30
84:8FE8  16  16   LDA $10
84:8FEA  16  16   AND #$00FF        ; Mask to the resource byte at +$10.
84:8FED  16  16   ASL A
84:8FEE  16  16   TAX
84:8FEF  16  16   LDA $7F8000,X     ; Fetch a long-indexed RAM word.
84:8FF3  16  16   STA $0000
84:8FF6  16  16   LDA $17
84:8FF8  16  16   AND #$00FF        ; Mask the cleared request index.
84:8FFB  16  16   ASL A             ; Double the index for a word offset.
84:8FFC  16  16   TAY
84:8FFD  16  16   CLC
84:8FFE  16  16   LDA ($31),Y       ; Read a relative word using +$31 as the base pointer.
84:9000  16  16   ADC $31           ; Add the base back to form the effective address.
84:9002  16  16   TAX
```

### 84:9083

Common request completion restores the ordinary data bank

```asm
; Source    M   X   Instruction       Interpretation
84:9083   8  16   PLB               ; Consume the saved $86 byte on the request path.
84:9084   8  16   PLP               ; Restore the saved widths.
```

### 84:9085

Return from the request service

```asm
; Source    M   X   Instruction       Interpretation
84:9085   8   8   RTL               ; The long return reaches the selected relay.
```

### 84:8EEA

Timer expiration concerns script state, not lifetime bounds

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30
84:8EEE   8   8   DEC $13           ; Decrement the byte before testing. A zero input wraps to $FF.
84:8EF0   8   8   BNE $84:8F4F      ; A nonzero result returns without marker changes.
84:8EF2   8   8   LDA #$AF          ; Select the sequence bank for this update.
84:8EF4   8   8   PHA
84:8EF5   8   8   PLB
84:8EF6   8   8   REP #$21
84:8EF8  16   8   LDA $14
84:8EFA  16   8   ADC #$0003        ; Step by one three-byte control record.
84:8EFD  16   8   LDY $0F
84:8EFF  16   8   BPL $84:8F38      ; A nonnegative marker takes the sequential address.
84:8F01  16   8   STA $14
84:8F03  16   8   ADC ($14)         ; The negative-marker path adds the relative word found after the record.
84:8F05  16   8   BRA $84:8F38      ; Both paths continue through a common state update.
```

### 84:8F07

Sequence start interprets a selector and a family byte

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP
84:8F08   8   8   PHB
84:8F09   8   8   REP #$30
84:8F0B  16  16   STA $000E         ; Save the selector before computing the family index.
84:8F0E  16  16   LDA $16
84:8F10  16  16   AND #$00FF        ; Use the low byte of +$16.
84:8F13  16  16   STA $000C
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C         ; Multiply the family by three for a long directory.
84:8F1B  16  16   TAX
84:8F1C  16  16   LDA $AFA000,X     ; Read the base address from the directory.
84:8F20  16  16   STA $14
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X     ; Read the bank byte separately.
84:8F28   8  16   PHA
84:8F29   8  16   PLB
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF
84:8F32  16  16   ASL A             ; Convert the selector to a word displacement.
84:8F33  16  16   TAY
84:8F34  16  16   LDA ($14),Y       ; Read the local relative offset.
84:8F36  16  16   ADC $14           ; Add the family base and enter common initialization.
```

### 84:8F38

Both sequence services update the same state bytes

```asm
; Source    M   X   Instruction       Interpretation
84:8F38  16  16   STA $14           ; Save the resulting cursor. This entry is also reached with X8, normalized immediately below.
84:8F3A  16  16   SEP #$30
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; First byte sets the duration.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Second byte supplies the marker tested by the weapon.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17           ; Third byte is the request index.
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17           ; Arm post-state processing.
84:8F4F   8   8   PLB
84:8F50   8   8   PLP               ; Restore the original accumulator and index widths.
```

### 84:8F51

Return from either sequence service

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; This weapon calls both helpers in byte mode.
```

### 82:833E

First-free weapon search returns Z clear on exhaustion

```asm
; Source    M   X   Instruction       Interpretation
82:833E   8   8   REP #$30
82:8340  16  16   LDX #$1228        ; Scan the same eight slots as the scheduler.
82:8343  16  16   LDA $0000,X       ; Check status and outer state together.
82:8346  16  16   BEQ $82:833B      ; Both bytes must be zero.
82:8348  16  16   TXA
82:8349  16  16   CLC
82:834A  16  16   ADC #$0040        ; Stride 64 bytes.
82:834D  16  16   TAX
82:834E  16  16   CPX #$1428        ; Stop at the start of the next pool.
82:8351  16  16   BCC $82:8343
82:8353  16  16   SEP #$20
82:8355   8  16   LDA #$01          ; Return A8 equal to one and leave X16.
82:8357   8  16   RTL
```

### 82:833B

Free slot in X with Z set

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Force Z set and restore the byte accumulator. The selected index stays wide.
82:833D   8  16   RTL
```

### 81:93AB

Player emission checks ownership and reserves a candidate

```asm
; Source    M   X   Instruction       Interpretation
81:93AB   8   8   LDA $35
81:93AD   8   8   CMP $67
81:93AF   8   8   BCS $81:9426      ; Reject when the active count reaches the selected limit.
81:93B1   8   8   LDA $1F0D
81:93B4   8   8   BNE $81:9426      ; A pending player shot marker blocks another attempt.
81:93B6   8   8   LDA $33
81:93B8   8   8   CMP #$08
81:93BA   8   8   BNE $81:93C0      ; Selection $0A bypasses the separate $08 ownership check.
81:93BC   8   8   LDA $7D
81:93BE   8   8   BNE $81:9426
81:93C0   8   8   JSL $82833E       ; Search for a free status word. No charge is debited on exhaustion.
```

### 81:93C4

A successful mapping precedes final activation

```asm
; Source    M   X   Instruction       Interpretation
81:93C4   8  16   BNE $81:9426      ; A failed pool search branches to cleanup.
81:93C6   8  16   JSR $94A5
81:93C9   8  16   BEQ $81:9426      ; Mapping can refuse ownership or empty energy.
81:93CB   8  16   INC A
81:93CC   8  16   STA $1F0D         ; Store actor plus one in the shot marker.
81:93CF   8  16   JSR $9FFA         ; Run the cue selector while preserving the candidate.
81:93D2   8  16   BIT $87
81:93D4   8  16   BVC $81:93E0      ; Skip the stop request when bit six is clear.
81:93D6   8  16   LDA #$40
81:93D8   8  16   TRB $87
81:93DA   8  16   LDA #$17
81:93DC   8  16   JSL $8088CD
81:93E0   8  16   STZ $59           ; Consume the request before the last gate.
81:93E2   8  16   LDA $3D
81:93E4   8  16   BNE $81:9426      ; A nonzero player +$3D leaves the candidate inactive even after a debit.
81:93E6   8  16   INC $35           ; Add one to player ownership at $0BDD.
81:93E8   8  16   INC $0000,X       ; Activate the weapon only now.
81:93EB   8  16   STZ $000B,X       ; Clear the variant byte.
81:93EE   8  16   JSR $9D3D         ; A separate auxiliary path runs after primary activation.
```

### 81:9426

Consume rejected requests

```asm
; Source    M   X   Instruction       Interpretation
81:9426   8  16   SEP #$10          ; Discard the wide index mode if it was selected.
81:9428   8   8   STZ $59           ; Clear the pending request even on rejection.
81:942A   8   8   RTS
```

### 81:94A5

Existing charged ownership can reject a request

```asm
; Source    M   X   Instruction       Interpretation
81:94A5   8  16   LDA $59
81:94A7   8  16   BEQ $81:94B4      ; Zero and one bypass this check.
81:94A9   8  16   CMP #$01
81:94AB   8  16   BEQ $81:94B4
81:94AD   8  16   LDA $7D
81:94AF   8  16   BEQ $81:94B4      ; Other requests need no charged owner.
81:94B1   8  16   LDA #$00          ; Return A zero and Z set for rejection.
81:94B3   8  16   RTS
```

### 81:94B4

Successive writes to the candidate selector

```asm
; Source    M   X   Instruction       Interpretation
81:94B4   8  16   TXY               ; Preserve the free slot address in Y.
81:94B5   8  16   LDA $59
81:94B7   8  16   LSR A
81:94B8   8  16   TAX
81:94B9   8  16   LDA $BA76,X       ; Initial mapping uses half the request.
81:94BC   8  16   STA $000A,Y       ; This first write is provisional.
81:94BF   8  16   BNE $81:94CE      ; Nonzero initial mappings bypass the actor-zero exception.
81:94C1   8  16   LDA $55
81:94C3   8  16   BEQ $81:94CE
81:94C5   8  16   LDA $63
81:94C7   8  16   BNE $81:94CE
81:94C9   8  16   LDA #$06
81:94CB   8  16   STA $000A,Y       ; Conditional actor-six override.
81:94CE   8  16   LDA $33
81:94D0   8  16   BEQ $81:952F      ; Selection zero keeps the provisional actor. Special weapons replace it below.
```

### 81:94D2

Selection $0A pays the ordinary Storm Tornado cost

```asm
; Source    M   X   Instruction       Interpretation
81:94D2   8  16   REP #$20
81:94D4  16  16   LDX $33           ; Wide X reads +$33 and +$34 together. The ordinary inventory mapping assumes +$34 is zero.
81:94D6  16  16   LDA $1F85,X       ; With X=$000A, this reads $1F8F.
81:94D9  16  16   BIT #$3F00
81:94DC  16  16   BEQ $81:9533      ; Reject zero whole-unit bits before modifying the energy word.
81:94DE  16  16   AND #$3FFF
81:94E1  16  16   SEC
81:94E2  16  16   SBC $BA92,X       ; At $86:BA9C the ordinary debit is $0100.
81:94E5  16  16   BPL $81:94EA
81:94E7  16  16   LDA #$0000        ; Negative results saturate at zero.
81:94EA  16  16   ORA #$C000
81:94ED  16  16   STA $1F85,X       ; Restore the high flag pair when writing energy.
81:94F0  16  16   STZ $0004         ; Ordinary actor adjustment is zero.
81:94F3  16  16   LDA $59
81:94F5  16  16   AND #$00FF
81:94F8  16  16   CMP #$0004
81:94FB  16  16   BNE $81:9518      ; Only request four incurs the extra debit and actor adjustment.
```

### 81:94FD

A charged request changes the actor before activation

```asm
; Source    M   X   Instruction       Interpretation
81:94FD  16  16   LDA $1F85,X
81:9500  16  16   AND #$3FFF
81:9503  16  16   SEC
81:9504  16  16   SBC $BAA4,X       ; Selection $0A subtracts another $0100 at $86:BAAE.
81:9507  16  16   BPL $81:950C
81:9509  16  16   LDA #$0000        ; Negative additional debit results clamp to zero.
81:950C  16  16   ORA #$C000
81:950F  16  16   STA $1F85,X
81:9512  16  16   LDA #$0009
81:9515  16  16   STA $0004         ; The charged adjustment is nine. Charged Storm Tornado enters actor $14 elsewhere.
```

### 81:9518

Final actor arithmetic is independent of the stage object families

```asm
; Source    M   X   Instruction       Interpretation
81:9518  16  16   SEP #$20
81:951A   8  16   LDA $33           ; Reload only the low selection byte.
81:951C   8  16   CMP #$02
81:951E   8  16   BNE $81:9524      ; Only selection two clears the variant at this point.
81:9520   8  16   TYX
81:9521   8  16   STZ $000B,X
81:9524   8  16   LSR A             ; Halve the unsigned selection.
81:9525   8  16   CLC
81:9526   8  16   ADC #$06          ; Add six.
81:9528   8  16   CLC
81:9529   8  16   ADC $0004         ; Add zero or nine. Selection $0A gives $0B or $14.
81:952C   8  16   STA $000A,Y       ; Replace the provisional selector in the candidate.
81:952F   8  16   LDA $000A,Y
81:9532   8  16   TYX               ; Restore the nonzero candidate address to X, setting Z clear.
81:9533   8  16   SEP #$20          ; Empty-energy rejection reaches this instruction with Z set.
81:9535   8  16   RTS
```

### 82:810B

Class zero has a bounded queue

```asm
; Source    M   X   Instruction       Interpretation
82:810B   8   8   LDA $00E8
82:810E   8   8   CMP #$20          ; Capacity is 32 pointers.
82:8110   8   8   BCS $82:811F      ; A full queue returns without erasing the previously written $81.
82:8112   8   8   ASL A
82:8113   8   8   TAX
82:8114   8   8   REP #$20
82:8116  16   8   TDC
82:8117  16   8   STA $0960,X       ; Append this direct-page address to the word array.
82:811A  16   8   SEP #$20
82:811C   8   8   INC $00E8         ; Update queue occupancy only after a successful append.
82:811F   8   8   RTL
```

### 80:CE3E

Pause selection cannot supply a ninth special-weapon index

```asm
; Source    M   X   Instruction       Interpretation
80:CE3E   8   8   LDA $0BDB         ; The current even selection is halved for comparison to the cursor.
80:CE41   8   8   LSR A
80:CE42   8   8   CMP $0A
80:CE44   8   8   BEQ $80:CE83      ; An unchanged cursor bypasses the update.
80:CE46   8   8   JSR $CE97
80:CE49   8   8   LDA $0A           ; Read the menu cursor again after preparing the switch.
80:CE4B   8   8   CMP #$09
80:CE4D   8   8   BCS $80:CE83      ; Indices nine and above skip the weapon write.
80:CE4F   8   8   ASL A
80:CE50   8   8   STA $0BDB         ; Cursor five produces the $0A selection at player +$33.
```

### 80:CE5F

Successful menu switch reinstalls the firing limit

```asm
; Source    M   X   Instruction       Interpretation
80:CE5F   8   8   LDX #$30
80:CE61   8   8   LDA $0BDB
80:CE64   8   8   CLC
80:CE65   8   8   ADC #$40
80:CE67   8   8   TAY
80:CE68   8   8   JSL $828000
80:CE6C   8   8   JSL $84A2A7
80:CE70   8   8   LDX $0A           ; Index the per-weapon limit by the raw cursor.
80:CE72   8   8   LDA $BAB8,X
80:CE75   8   8   STA $0C0F         ; Write the selected limit into player +$67.
80:CE78   8   8   STZ $0BDD         ; Clear the total active count.
80:CE7B   8   8   STZ $0C0B
80:CE7E   8   8   LDA #$40
80:CE80   8   8   TSB $1F24         ; Signal the update.
```

### 81:9A0A

Forward selection wraps to the base weapon

```asm
; Source    M   X   Instruction       Interpretation
81:9A0A   8   8   STZ $33           ; Clear the even player selection instead of advancing from $10 to $12.
81:9A0C   8   8   LDA #$04
81:9A0E   8   8   STA $1F12
81:9A11   8   8   BRA $81:9A3F      ; Continue through common selection handling.
```

### 81:9A13

Forward cycling also caps at the eighth special weapon

```asm
; Source    M   X   Instruction       Interpretation
81:9A13   8   8   BIT #$10
81:9A15   8   8   BEQ $81:9A65
81:9A17   8   8   LDA $33           ; Read the current even weapon selection.
81:9A19   8   8   CMP #$10
81:9A1B   8   8   BEQ $81:9A0A      ; At $10, wrap to zero.
81:9A1D   8   8   INC $33
81:9A1F   8   8   INC $33           ; Otherwise add two in total.
81:9A21   8   8   LDX $33
81:9A23   8   8   BIT $1F86,X       ; Check the ownership bit of the candidate high byte.
81:9A26   8   8   BVC $81:9A17      ; Skip unowned choices, testing the upper bound on every iteration.
```

### 81:9A3F

Cycling applies the same limit table

```asm
; Source    M   X   Instruction       Interpretation
81:9A3F   8   8   LDA $33
81:9A41   8   8   LSR A             ; Halve the chosen even index.
81:9A42   8   8   TAX
81:9A43   8   8   LDA $BAB8,X
81:9A46   8   8   STA $67           ; Store the simultaneous firing limit at player +$67.
```

### 84:9B43

A receiver can test the active weapon even on a skipped display frame

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F
84:9B49   8  16   STA $27
84:9B4B   8  16   BEQ $84:9B79      ; Receiver HP after masking must be nonzero.
84:9B4D   8  16   LDA $30
84:9B4F   8  16   BNE $84:9B79      ; A blocked receiver does not scan.
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79      ; The receiver needs a nonzero view byte.
84:9B55   8  16   LDX #$1228        ; Examine the eight player weapon records in order.
84:9B58   8  16   SEP #$20
84:9B5A   8  16   LDA $0000,X
84:9B5D   8  16   BEQ $84:9B6D      ; An inactive weapon cannot hit.
84:9B5F   8  16   LDA $0030,X
84:9B62   8  16   BNE $84:9B6D      ; A nonzero weapon +$30 prevents the test. The weapon view byte is not checked at this site.
84:9B64   8  16   JSL $849C0E
84:9B68   8  16   BCC $84:9B6D      ; A failed overlap advances the scan.
84:9B6A   8  16   JMP $9E10         ; Transfer the first overlap to hit handling.
```

### 84:9B6D

Complete or continue the player weapon scan

```asm
; Source    M   X   Instruction       Interpretation
84:9B6D   8  16   REP #$21
84:9B6F  16  16   TXA
84:9B70  16  16   ADC #$0040        ; Advance one 64-byte weapon slot.
84:9B73  16  16   TAX
84:9B74  16  16   CMP #$1428        ; Stop at the exclusive end.
84:9B77  16  16   BCC $84:9B58
84:9B79  16  16   SEP #$30
84:9B7B   8   8   LDA #$00          ; No qualifying contact returns zero.
84:9B7D   8   8   RTL
```

### 84:9C0E

Reject a missing receiver descriptor

```asm
; Source    M   X   Instruction       Interpretation
84:9C0E   8  16   PHY
84:9C0F   8  16   LDY $20           ; Receiver at D must supply a 16-bit descriptor.
84:9C11   8  16   BNE $84:9C16
84:9C13   8  16   PLY
84:9C14   8  16   CLC               ; Missing descriptor returns carry clear.
84:9C15   8  16   RTL
```

### 84:9C16

Reject a missing weapon descriptor

```asm
; Source    M   X   Instruction       Interpretation
84:9C16   8  16   LDY $0020,X       ; Read the current +$20 word from the candidate weapon.
84:9C19   8  16   BNE $84:9C1E
84:9C1B   8  16   PLY
84:9C1C   8  16   CLC               ; A zero address cannot overlap.
84:9C1D   8  16   RTL
```

### 84:9C1E

Preserve both integer positions and both direction bytes

```asm
; Source    M   X   Instruction       Interpretation
84:9C1E   8  16   REP #$20
84:9C20  16  16   PHX
84:9C21  16  16   LDA $0005,X       ; Weapon X and Y go to absolute scratch words.
84:9C24  16  16   STA $0004
84:9C27  16  16   LDA $0008,X
84:9C2A  16  16   STA $0006
84:9C2D  16  16   LDA $05           ; The receiver supplies the other origin.
84:9C2F  16  16   STA $000C
84:9C32  16  16   LDA $08
84:9C34  16  16   STA $000E
84:9C37  16  16   SEP #$20
84:9C39   8  16   LDA $0011,X       ; Save weapon flags for the horizontal offset sign.
84:9C3C   8  16   STA $0008
84:9C3F   8  16   LDA $11
84:9C41   8  16   STA $0009
84:9C44   8  16   LDY $0020,X       ; Y now addresses the weapon descriptor.
84:9C47   8  16   LDX $20           ; X now addresses the receiver descriptor.
84:9C49   8  16   PHD
84:9C4A   8  16   PEA $0000
84:9C4D   8  16   PLD               ; Use zero direct page for the scratch arithmetic.
```

### 84:9C4E

Combine contact half extents as bytes

```asm
; Source    M   X   Instruction       Interpretation
84:9C4E   8  16   LDA $0002,X
84:9C51   8  16   CLC
84:9C52   8  16   ADC $0002,Y       ; Add the weapon half width at descriptor byte two.
84:9C55   8  16   STA $00
84:9C57   8  16   STZ $01           ; Discard overflow above one byte.
84:9C59   8  16   LDA $0003,X
84:9C5C   8  16   CLC
84:9C5D   8  16   ADC $0003,Y       ; Add the weapon half height at descriptor byte three.
84:9C60   8  16   STA $02
84:9C62   8  16   STZ $03           ; Zero-extend the low byte of this sum.
```

### 84:9C64

Apply the weapon horizontal offset with facing

```asm
; Source    M   X   Instruction       Interpretation
84:9C64   8  16   REP #$21
84:9C66  16  16   LDA $0000,Y       ; Read the signed weapon X displacement from descriptor byte zero.
84:9C69  16  16   AND #$00FF
84:9C6C  16  16   BIT #$0080
84:9C6F  16  16   BEQ $84:9C74
84:9C71  16  16   ORA #$FF00        ; Extend a negative byte to a signed word.
84:9C74  16  16   BIT $07           ; Word BIT includes the saved weapon flags as its high byte.
84:9C76  16  16   BVC $84:9C7C      ; When flag bit six is set, negate the signed offset.
84:9C78  16  16   EOR #$FFFF
84:9C7B  16  16   INC A
84:9C7C  16  16   STA $0A           ; Store the oriented displacement.
84:9C7E  16  16   STZ $10
```

### 84:9C80

Compare the inclusive horizontal interval

```asm
; Source    M   X   Instruction       Interpretation
84:9C80  16  16   LDA $0000,X
84:9C83  16  16   AND #$00FF
84:9C86  16  16   BIT #$0080
84:9C89  16  16   BEQ $84:9C8E
84:9C8B  16  16   ORA #$FF00
84:9C8E  16  16   BIT $08           ; Independently mirror the receiver displacement.
84:9C90  16  16   BVC $84:9C96
84:9C92  16  16   EOR #$FFFF
84:9C95  16  16   INC A
84:9C96  16  16   ADC $0C           ; Form the receiver center.
84:9C98  16  16   SEC
84:9C99  16  16   SBC $04
84:9C9B  16  16   SEC
84:9C9C  16  16   SBC $0A           ; Subtract the weapon center.
84:9C9E  16  16   BPL $84:9CA6
84:9CA0  16  16   DEC $10
84:9CA2  16  16   EOR #$FFFF        ; Convert a negative separation to its magnitude.
84:9CA5  16  16   INC A
84:9CA6  16  16   STA $04
84:9CA8  16  16   LDA $00
84:9CAA  16  16   SEC
84:9CAB  16  16   SBC $04           ; Carry set includes exact contact at the sum of half widths.
84:9CAD  16  16   INC A
84:9CAE  16  16   STA $04
84:9CB0  16  16   BIT $0F
84:9CB2  16  16   BMI $84:9CB8
84:9CB4  16  16   EOR #$FFFF
84:9CB7  16  16   INC A
84:9CB8  16  16   STA $00
84:9CBA  16  16   BCC $84:9D01      ; A separated X pair exits with carry clear.
```

### 84:9CBC

Repeat for signed vertical offsets with no horizontal mirroring

```asm
; Source    M   X   Instruction       Interpretation
84:9CBC  16  16   LDA $0001,Y       ; Read the weapon Y displacement at descriptor byte one.
84:9CBF  16  16   AND #$00FF
84:9CC2  16  16   BIT #$0080
84:9CC5  16  16   BEQ $84:9CCA
84:9CC7  16  16   ORA #$FF00
84:9CCA  16  16   STA $0A
84:9CCC  16  16   STZ $10           ; Clear the orientation scratch before the second separation test.
84:9CCE  16  16   LDA $0001,X
84:9CD1  16  16   AND #$00FF
84:9CD4  16  16   BIT #$0080
84:9CD7  16  16   BEQ $84:9CDC
84:9CD9  16  16   ORA #$FF00
84:9CDC  16  16   CLC
84:9CDD  16  16   ADC $0E           ; Offset the receiver integer Y.
84:9CDF  16  16   SEC
84:9CE0  16  16   SBC $06
84:9CE2  16  16   SEC
84:9CE3  16  16   SBC $0A           ; Subtract weapon Y and its offset.
84:9CE5  16  16   BPL $84:9CED
84:9CE7  16  16   DEC $10
84:9CE9  16  16   EOR #$FFFF
84:9CEC  16  16   INC A
84:9CED  16  16   STA $06
84:9CEF  16  16   LDA $02
84:9CF1  16  16   SEC
84:9CF2  16  16   SBC $06           ; The half-height comparison also includes equality.
84:9CF4  16  16   INC A
84:9CF5  16  16   STA $06
84:9CF7  16  16   BIT $0F
84:9CF9  16  16   BMI $84:9CFF
84:9CFB  16  16   EOR #$FFFF
84:9CFE  16  16   INC A
84:9CFF  16  16   STA $02
84:9D01  16  16   SEP #$20
84:9D03   8  16   PLD               ; Restore the previous direct page. Carry survives the epilogue.
84:9D04   8  16   PLX
84:9D05   8  16   PLY
84:9D06   8  16   RTL
```

### 84:9E10

Shared motion does not imply a shared damage column

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20
84:9E12  16  16   STX $1F1E         ; Save the selected weapon slot pointer.
84:9E15  16  16   LDA $000A,X       ; The actual pool ID survives dispatch and is read here.
84:9E18  16  16   AND #$00FF
84:9E1B  16  16   STA $0000
84:9E1E  16  16   LDA $28
84:9E20  16  16   AND #$00FF        ; Use the receiver response class.
84:9E23  16  16   ASL A
84:9E24  16  16   TAY
84:9E25  16  16   LDA $EF37,Y       ; Read a receiver-specific row offset.
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000         ; Add the original weapon selector to that offset.
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20
84:9E2F   8  16   STZ $0005
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D         ; Publish that selector in $1F1D.
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA
84:9E40   8  16   LDA $EF37,Y       ; The result byte can select a special response via its sign.
84:9E43   8  16   BPL $84:9E53
```

### 80:CE53

Prepare nonzero menu selections

```asm
; Source    M   X   Instruction       Interpretation
80:CE53   8   8   CMP #$00
80:CE55   8   8   BEQ $80:CE5F      ; The Buster bypasses this request.
80:CE57   8   8   CLC
80:CE58   8   8   ADC #$3E          ; Translate the even weapon byte for selection processing.
80:CE5A   8   8   TAY
80:CE5B   8   8   JSL $808A7B
```

### 80:CE83

Menu paths converge without forcing a ninth weapon

```asm
; Source    M   X   Instruction       Interpretation
80:CE83   8   8   REP #$30
80:CE85  16  16   LDA $0BDB         ; Reuse the current selection when the menu skipped the assignment.
80:CE88  16  16   AND #$00FF        ; Keep its low byte only.
80:CE8B  16  16   CLC
80:CE8C  16  16   ADC #$0100
80:CE8F  16  16   TAY
80:CE90  16  16   JSL $828011
80:CE94  16  16   SEP #$30
80:CE96   8   8   RTS
```

### 81:9A28

The selected forward-cycle candidate reaches common setup

```asm
; Source    M   X   Instruction       Interpretation
81:9A28   8   8   LDX $1F7A
81:9A2B   8   8   LDA #$02
81:9A2D   8   8   ORA $BAC2,X
81:9A30   8   8   STA $11           ; Refresh the player flags.
81:9A32   8   8   STZ $1F12
81:9A35   8   8   LDA $33           ; Use the chosen even selection for setup.
81:9A37   8   8   CLC
81:9A38   8   8   ADC #$3E
81:9A3A   8   8   TAY
81:9A3B   8   8   JSL $808A7B
```

### 81:93F1

Store the primary pose tag after successful activation

```asm
; Source    M   X   Instruction       Interpretation
81:93F1   8  16   LDA $1F0D
81:93F4   8  16   AND #$FF
81:93F6   8  16   TAY
81:93F7   8  16   LDA $BB1F,Y       ; Look up whether this shot updates pose state.
81:93FA   8  16   BEQ $81:9426      ; No pose update still leaves the primary weapon active.
81:93FC   8  16   LDA #$10
81:93FE   8  16   STA $50
81:9400   8  16   STZ $6F
81:9402   8  16   LDA $13
81:9404   8  16   STA $0001
81:9407   8  16   PHX
81:9408   8  16   LDA $0F
81:940A   8  16   AND #$0F
81:940C   8  16   CLC
81:940D   8  16   ADC $0000
81:9410   8  16   JSL $848F07       ; Start the player sequence.
81:9414   8  16   PLX
81:9415   8  16   LDA $0F
81:9417   8  16   AND #$0F
81:9419   8  16   CLC
81:941A   8  16   ADC $0000
81:941D   8  16   ASL A
81:941E   8  16   STA $003C,X       ; Write the resulting doubled pose selector into the weapon slot.
81:9421   8  16   LDA $0001
81:9424   8  16   STA $13           ; Restore the player countdown.
```

### 84:9003

Request list occupancy test

```asm
; Source    M   X   Instruction       Interpretation
84:9003  16  16   LDA $00A3         ; Read the existing queue offset.
84:9006  16  16   AND #$00FF
84:9009  16  16   TAY
84:900A  16  16   SEP #$20
84:900C   8  16   LDA $0000,X       ; Test the leading byte at the computed request address.
84:900F   8  16   BEQ $84:9083      ; A zero byte exits to bank and status restoration.
```

## Sources

- `docs/native-pause-menus.md`
- `XSharp/Engine/NativePauseMenu.cs`
- `docs/parity/native-dispatch/x1.md`
- `docs/parity/native-code/x1/x1-buster-charge.md`
- `docs/parity/native-code/x1/x1-service-80d2c1.md`
- `docs/parity/native-code/x1/x1-service-849b03.md`
- `docs/parity/native-code/x1/x1-rolling-shield.md`
- `docs/parity/native-code/x1/x1-stage-variant.md`

## Open questions

- The pause write accepts cursor values below nine and forward cycling wraps at $10. Substituting a hypothetical even selection $12 in the final actor formula would give $0F or $18, outside those observed selection paths. Their bridges are verified. No live producer for either alias was established.
- The timing calculation starts at a clean phase and latch, uses the original duration and marker bytes, assumes in-bounds uninterrupted updates and excludes external state edits. The stationary terminal link at $AF:DAD8 points back three bytes. The travel control loop at $AF:DAE6 points back twelve bytes and repeats every eight active steps. No rendering or runtime timing was tested.
- The nominal camera-relative submission intervals are X from -96 through 351 and Y from -80 through 303. The lifetime intervals are X from -32 through 287 and Y from -128 through 351. The overlap scan checks the receiver view flag and both contact gates. It can still inspect a live weapon on skipped display steps or while phase four is pending. Actual contact order depends on the receiver and scheduler.
- The short data references use the ordinary $86 mapping unless the helper installs a different bank. The common post-state request lookup is traced only through the control decision and restoration. This review does not establish visual fidelity, sound behavior or full managed firing parity.

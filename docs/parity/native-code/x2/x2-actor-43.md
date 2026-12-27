# X2 — Raider Killer introduction and scanner fragment handshake

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Type 3 ID $43 is a transient controller requested by Raider Killer ($33) during its introductory sequence if the live scanner count $1F59 is nonzero. The earlier scanner $3D and this controller share routines and family $74. Their state tables select different paths. In particular $43 signals completion through $1F58 without raising the scanner count. It creates type 0 ID $14 records that converge in two groups, then later requests an outgoing group. Each of those records has a raw back link. The controller itself runs a 72-visit initial phase, a gated sequence, then a 64-visit departure. Its acknowledgment precedes the outgoing allocation. Cleanup occurs independently of the final fragment count.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0D18 | 960 | Fifteen 64-byte records. Ascending order determines whether a newly allocated controller runs on the current pass. | `80:D1C3`, `80:D1D8`, `80:D1DB`, `00:DAE7` |
| Low WRAM | $1518 | 768 | Sixteen 48-byte records. Allocation can end with fewer helpers than requested. | `00:DA7F`, `00:DA89`, `00:DA8D` |
| Low WRAM | $1F58 | 1 | Shared acknowledgment. Parent clears before requesting the controller. Initialization writes two and the terminal marker restores zero. | `03:9FEE`, `03:A012`, `03:C72A`, `03:C776` |
| Low WRAM | $1F59 | 1 | Scanner result and parent repetition limit. The placed scanner's count-writing path is absent from the $43 substate table. | `03:C223`, `03:C523`, `03:C52B`, `03:9FE6`, `03:A0A5` |
| Low WRAM | $1F25 | 8 | Scheduler gates through $1F2C inclusive. The controller sets them to $7F and later to zero, without restoring previous values. | `03:C487`, `03:C48D`, `03:C49C`, `03:C54C`, `03:C561`, `80:CEE4`, `80:CED7` |
| Low WRAM | $00C9 | 5 | Two mode bytes and three equal levels at $CB, $CC and $CD. The levels step from zero to 16 and back to zero. | `03:C4DF`, `03:C4E4`, `03:C4E7`, `03:C4F9`, `03:C537` |
| Low WRAM | $09CC | 1 | Global tick used with the two output masks, independently of the phase countdown. | `03:C266`, `03:C3F5`, `03:C3FE` |
| Raider Killer | +$03 | 1 | Parent substate for action six. Allocation attempts advance it to two even when the selector was not written. | `03:9FD3`, `03:A00F`, `03:A02F` |
| Raider Killer | +$3F | 1 | Completed introduction passes. Late comparison uses the live scanner count. | `03:A09F`, `03:A0A3`, `03:A0A5` |
| Type 3 controller | +$00 | 1 | Activation becomes $80 while the restricted scan is required and one on restoration. | `03:C4A1`, `03:C566`, `80:D1EF` |
| Type 3 controller | +$01 | 1 | Main state offset zero initializes, two runs and four clears the record. | `03:C70B`, `03:C737`, `03:C409` |
| Type 3 controller | +$02 | 1 | Action offsets zero, two and four select the 72-visit inbound stage, gated sequence and 64-visit departure. | `03:C739`, `03:C73E`, `03:C25D`, `03:C783` |
| Type 3 controller | +$03 | 1 | Even index into the current action table. Inbound and central each have six choices. Departure has three. | `03:C250`, `03:C74B`, `03:C78A` |
| Type 3 controller | +$05 | 2 | Integer X copied from the requesting enemy, then passed to child center +$29. | `03:A001`, `03:A003`, `03:C5E9`, `03:C5EB` |
| Type 3 controller | +$08 | 2 | Integer Y copied into the controller and then to child +$2B. | `03:A006`, `03:A008`, `03:C5EE`, `03:C5F0` |
| Type 3 controller | +$0A | 1 | Type 3 ID $43. The $80 directory mirror corresponds to bank $00 at the same low address. | `03:9FFC`, `80:D221` |
| Type 3 controller | +$0F | 1 | Current record flags. The low seven bits drive a one-time request and bit 7 ends selected waits. | `03:C5FA`, `03:C5FC`, `03:C600`, `03:C772` |
| Type 3 controller | +$16 | 1 | Family $74 from normal DB=$06 metadata at $A3D1. Both $43 and $3D use pair $74,$75. The three-byte entry at $2F:A15C resolves to $2F:DA41. | `03:C716`, `03:C5DB`, `03:C5DD` |
| Type 3 controller | +$20 | 2 | Descriptor offset computed as $D46A plus five times the variant. This controller installs $D474. | `03:C2F6`, `03:C304`, `03:C307` |
| Type 3 controller | +$2F | 1 | Initialization writes one. No further local interpretation is required for the timed sequence. | `03:C71E` |
| Type 3 controller | +$33 | 1 | Variant two selects sequences six, two and nine through offsets four, zero and seven. | `03:C728`, `03:C2D5`, `03:C2EB`, `03:C50A` |
| Type 3 controller | +$34 | 1 | Countdown of 60 eligible visits during the central hold. | `03:C508`, `03:C765` |
| Type 3 controller | +$35 | 1 | Counter incremented for each successful child. Inbound children report arrival and then wait for $FF. Outbound children decrement on leaving, and equality with four triggers the negative signal. | `03:C27D`, `03:C5CC`, `03:C69E`, `03:C2D3`, `03:C433`, `03:C45F`, `03:C465`, `03:C6F7` |
| Type 3 controller | +$36 | 1 | Inbound intervals reload 24, departure intervals reload 32. Both countdowns run after the selected substate. | `03:C72F`, `03:C253`, `03:C264`, `03:C77B`, `03:C3E1`, `03:C3EF` |
| Type 3 controller | +$37 | 1 | Inbound mask shifts from seven to zero. Departure uses three, then $83 to mark the final interval. | `03:C733`, `03:C257`, `03:C77F`, `03:C3EB` |
| Type 0 child | +$01 | 1 | Initialization, motion and retirement are selected by offsets zero, two and four. | `03:C609`, `03:C666`, `03:C6B1`, `03:C6FE` |
| Type 0 child | +$02 | 1 | For arrivals, zero moves and two polls. For delayed outgoing children, a nonzero latch enables motion after observing the negative signal. | `03:C668`, `03:C672`, `03:C698`, `03:C6B8`, `03:C6C7` |
| Type 0 child | +$0A | 1 | Type 0 selector $14. | `03:C5D3`, `80:D001` |
| Type 0 child | +$0B | 1 | Low bits select one of eight directions. Bit 7 selects outgoing. Values $84 through $87 wait initially, $80 through $83 move immediately after setup. | `03:C293`, `03:C2BE`, `03:C448`, `03:C614`, `03:C6B4` |
| Type 0 child | +$1A | 4 | Two signed 8.8 speeds. X is added and upward Y subtracted. Nonzero components have magnitude $0C00. | `03:C62F`, `03:C634`, `03:C64A`, `03:C64F`, `03:C68F`, `03:C6CD` |
| Type 0 child | +$29 | 4 | Integer owner X and Y, retained as the target for inbound motion or the initial center of outgoing records. | `03:C5EB`, `03:C5F0`, `03:C683`, `03:C689`, `03:C63F`, `03:C643` |
| Type 0 child | +$2D | 2 | Raw controller slot address. Polling and decrements use this address without verifying the current occupant. | `03:C5F4`, `03:C69C`, `03:C6A6`, `03:C6BE`, `03:C6F5` |
| Data bank $06 | $D491 | 32 | Eight signed X,Y word pairs at four-byte stride. Indices zero through three start 264 pixels from center on both axes. Four through seven start 264 pixels away on one axis. | `03:C61F`, `03:C627` |
| Data bank $06 | $D4B1 | 32 | Eight inward velocity pairs. At 12 pixels per active update, 22 moves cover 264 pixels. Equality is tested before the following movement. | `03:C62C`, `03:C631`, `03:C683`, `03:C689` |
| Data bank $06 | $D4D1 | 32 | Eight opposite velocity pairs at the same stride. Outgoing children leave when relative X falls outside -32 through 287 or Y outside -16 through 239. | `03:C647`, `03:C64C`, `03:C6E0`, `03:C6EF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FC14` | `A9 FD` | `80` | `80:FDA9` | `80:D225` | Type 3 ID $43 uses a word at $FB8E + $86. |
| `80:FBF4` | `59 FD` | `80` | `80:FD59` | `80:D225` | Type 3 ID $33 uses the Raider Killer bridge. |
| `80:F5C2` | `30 F6` | `80` | `80:F630` | `80:D005` | Type 0 ID $14 uses a different pool and word table. |
| `03:9E89` | `8F 9E` | `03` | `03:9E8F` | `03:9E86` | Parent initial lifecycle. |
| `03:9E9F` | `D3 9F` | `03` | `03:9FD3` | `03:9E96` | Parent action six. |
| `03:C47B` | `18 C5` | `03` | `03:C518` | `03:C46E` | The placed scanner's offset six reaches the count writer at $C518. |
| `03:9FDC` | `E6 9F` | `03` | `03:9FE6` | `03:9FD5` | Offset $00. Check the count and request a child. |
| `03:9FDE` | `12 A0` | `03` | `03:A012` | `03:9FD5` | Offset $02. Wait for acknowledgment. |
| `03:C710` | `16 C7` | `03` | `03:C716` | `03:C70D` | Offset $00. Initialize. |
| `03:C712` | `3E C7` | `03` | `03:C73E` | `03:C70D` | Offset $02. Run the selected action. |
| `03:C714` | `92 C5` | `03` | `03:C592` | `03:C70D` | Offset $04. Release locally. |
| `03:C743` | `4E C2` | `03` | `03:C24E` | `03:C740` | Offset $00. Inbound fragments. |
| `03:C745` | `49 C7` | `03` | `03:C749` | `03:C740` | Offset $02. Gated sequence. |
| `03:C747` | `88 C7` | `03` | `03:C788` | `03:C740` | Offset $04. Outgoing fragments. |
| `03:C271` | `7D C2` | `03` | `03:C27D` | `03:C250` | Offset $00. Create axial group. |
| `03:C273` | `A2 C2` | `03` | `03:C2A2` | `03:C250` | Offset $02. Wait for arrivals. |
| `03:C275` | `AB C2` | `03` | `03:C2AB` | `03:C250` | Offset $04. Create diagonal group. |
| `03:C277` | `CD C2` | `03` | `03:C2CD` | `03:C250` | Offset $06. Signal release. |
| `03:C279` | `E3 C2` | `03` | `03:C2E3` | `03:C250` | Offset $08. Wait for bit seven. |
| `03:C27B` | `0F C3` | `03` | `03:C30F` | `03:C250` | Offset $0A. Idle until timer. |
| `03:C752` | `81 C4` | `03` | `03:C481` | `03:C74B` | Offset $00. Restrict other updates. |
| `03:C754` | `DF C4` | `03` | `03:C4DF` | `03:C74B` | Offset $02. Set controls. |
| `03:C756` | `F5 C4` | `03` | `03:C4F5` | `03:C74B` | Offset $04. Raise levels. |
| `03:C758` | `5E C7` | `03` | `03:C75E` | `03:C74B` | Offset $06. Hold without count increment. |
| `03:C75A` | `33 C5` | `03` | `03:C533` | `03:C74B` | Offset $08. Lower levels. |
| `03:C75C` | `6E C7` | `03` | `03:C76E` | `03:C74B` | Offset $0A. Acknowledge on marker. |
| `03:C790` | `33 C4` | `03` | `03:C433` | `03:C78A` | Offset $00. Create outgoing group. |
| `03:C792` | `5D C4` | `03` | `03:C45D` | `03:C78A` | Offset $02. Wait for count four. |
| `03:C794` | `6B C4` | `03` | `03:C46B` | `03:C78A` | Offset $04. No further child requests. |
| `03:C60E` | `14 C6` | `03` | `03:C614` | `03:C60B` | Offset $00. Initialize a fragment. |
| `03:C610` | `6E C6` | `03` | `03:C66E` | `03:C60B` | Offset $02. Run child action. |
| `03:C612` | `07 C7` | `03` | `03:C707` | `03:C60B` | Offset $04. Clear its header. |
| `03:C67B` | `7F C6` | `03` | `03:C67F` | `03:C674` | Offset $00. Move toward center or report. |
| `03:C67D` | `A4 C6` | `03` | `03:C6A4` | `03:C674` | Offset $02. Wait for negative count. |
| `80:FDAA` | `0B C7 03` | encoded | `03:C70B` | `80:FDA9` | Call the requested controller. |
| `80:FD5A` | `84 9E 03` | encoded | `03:9E84` | `80:FD59` | Enter Raider Killer. |
| `03:9FD0` | `59 D8 00` | encoded | `00:D859` | `03:9FCF` | Submit the parent. |
| `03:9FD9` | `59 D8 00` | encoded | `00:D859` | `03:9FD8` | Common parent output. |
| `03:9FEC` | `AA A0` | `03` | `03:A0AA` | `03:9FEB` | Bypass the repeat sequence at zero. |
| `03:9FF2` | `E5 DA 00` | encoded | `00:DAE5` | `03:9FF1` | Find a free type 3 header. Return with A8 and X16. |
| `03:A02A` | `1E 85 00` | encoded | `00:851E` | `03:A029` | Send the control request. |
| `03:C717` | `22 DA 00` | encoded | `00:DA22` | `03:C716` | Apply common defaults and select family $74 for ID $43. |
| `03:C723` | `90 C6 08` | encoded | `08:C690` | `03:C722` | Install sequence ten. |
| `03:C26E` | `59 D8 00` | encoded | `00:D859` | `03:C26D` | Otherwise request camera-tested output. |
| `03:C285` | `7D DA 00` | encoded | `00:DA7D` | `03:C284` | Find a free type 0 header. Retries can arrive with X16. |
| `03:C28B` | `CC C5` | `03` | `03:C5CC` | `03:C28A` | Fill shared fields and increment owner count. |
| `03:C2B3` | `7D DA 00` | encoded | `00:DA7D` | `03:C2B2` | Request a type 0 slot. Retries retain X16. |
| `03:C2B9` | `CC C5` | `03` | `03:C5CC` | `03:C2B8` | Initialize and link a helper. |
| `03:C2DB` | `90 C6 08` | encoded | `08:C690` | `03:C2DA` | For variant two select sequence six. |
| `03:C2E4` | `73 C6 08` | encoded | `08:C673` | `03:C2E3` | Advance once. |
| `03:C2F1` | `90 C6 08` | encoded | `08:C690` | `03:C2F0` | Select the sequence matching the variant. |
| `03:C74F` | `59 D8 00` | encoded | `00:D859` | `03:C74E` | Request output after each handler. |
| `03:C482` | `64 DC 08` | encoded | `08:DC64` | `03:C481` | Save or update player control state. |
| `03:C4AD` | `FB 84 00` | encoded | `00:84FB` | `03:C4AC` | Issue a control request without inspecting its payload. |
| `03:C510` | `90 C6 08` | encoded | `08:C690` | `03:C50F` | Select sequence nine. |
| `03:C75F` | `73 C6 08` | encoded | `08:C673` | `03:C75E` | Advance once. |
| `03:C763` | `FA C5` | `03` | `03:C5FA` | `03:C762` | Consume the local marker when set. |
| `03:C605` | `1E 85 00` | encoded | `00:851E` | `03:C604` | Send one request. No audio data is inspected. |
| `03:C549` | `9C DC 08` | encoded | `08:DC9C` | `03:C548` | Restore player control state. |
| `03:C56D` | `FB 84 00` | encoded | `00:84FB` | `03:C56C` | Send a control request. |
| `03:C573` | `90 C6 08` | encoded | `08:C690` | `03:C572` | Install sequence 21. |
| `03:C76F` | `73 C6 08` | encoded | `08:C673` | `03:C76E` | Advance sequence 21. |
| `03:C78E` | `E1 C3` | `03` | `03:C3E1` | `03:C78D` | Run its independent lifetime after each substate. |
| `03:C43B` | `7D DA 00` | encoded | `00:DA7D` | `03:C43A` | Request a type 0 slot. Retries enter with X16. |
| `03:C441` | `CC C5` | `03` | `03:C5CC` | `03:C440` | Populate the child with a back link. |
| `03:C455` | `90 C6 08` | encoded | `08:C690` | `03:C454` | Set sequence ten. |
| `03:C404` | `59 D8 00` | encoded | `00:D859` | `03:C403` | Submit the actor. |
| `03:C593` | `5C DB 00` | encoded | `00:DB5C` | `03:C592` | Clear selected header words without writing a marker status or checking child ownership. |
| `80:F631` | `09 C6 03` | encoded | `03:C609` | `80:F630` | Enter the linked child with byte A and indexes. |
| `03:C661` | `90 C6 08` | encoded | `08:C690` | `03:C660` | Select sequences eleven through eighteen. |
| `03:C66B` | `59 D8 00` | encoded | `00:D859` | `03:C66A` | Submit before the first movement. |
| `03:C678` | `59 D8 00` | encoded | `00:D859` | `03:C677` | Request output even while waiting. |
| `03:C690` | `AF D9 00` | encoded | `00:D9AF` | `03:C68F` | Add X and subtract upward Y at 12 pixels per nonzero axis. |
| `03:C6CA` | `59 D8 00` | encoded | `00:D859` | `03:C6C9` | This visit ends with output only. |
| `03:C6CE` | `AF D9 00` | encoded | `00:D9AF` | `03:C6CD` | Integrate the stored velocities. |
| `03:C704` | `59 D8 00` | encoded | `00:D859` | `03:C703` | Submit without touching the owner. |
| `03:C708` | `5C DB 00` | encoded | `00:DB5C` | `03:C707` | Release only this slot's selected words. |
| `80:CEDD` | `C3 CF` | `80` | `80:CFC3` | `80:CEDC` | Restricted type 0 pass. |
| `80:CEE2` | `A1 CF` | `80` | `80:CFA1` | `80:CEE1` | Run ordinary type 0 visits. |
| `80:CEEA` | `E3 D1` | `80` | `80:D1E3` | `80:CEE9` | Restricted enemy scan. |
| `80:CEEF` | `C1 D1` | `80` | `80:D1C1` | `80:CEEE` | A type 0 child allocated here missed the earlier scan on this path. |
| `80:D1CE` | `11 D2` | `80` | `80:D211` | `80:D1CD` | Visit the body. |
| `80:D1F2` | `1B D2` | `80` | `80:D21B` | `80:D1F1` | A negative byte runs the controller. |
| `80:D1FB` | `34 D8 00` | encoded | `00:D834` | `80:D1FA` | Output-only service. |
| `03:C472` | `59 D8 00` | encoded | `00:D859` | `03:C471` | Submit after the handler. |
| `03:C519` | `73 C6 08` | encoded | `08:C673` | `03:C518` | Advance the scan. |
| `03:C51D` | `FA C5` | `03` | `03:C5FA` | `03:C51C` | Consume a pending marker. |
| `03:C1FB` | `22 DA 00` | encoded | `00:DA22` | `03:C1FA` | Common enemy setup. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D211

Ordinary type 3 dispatch in the $80 mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22           ; Snapshot integer X.
80:D217  16   8   LDA $08
80:D219  16   8   STA $24           ; Snapshot Y.
80:D21B  16   8   SEP #$20          ; Use byte A. Restricted calls can also enter here with byte A already selected.
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear the high output bit.
80:D221   8   8   LDA $0A           ; Read the event ID.
80:D223   8   8   ASL A             ; Double the byte.
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Resolve $33, $3D and $43 through program-bank words.
```

### 80:FDA9

Type 3 ID $43.

```asm
; Source    M   X   Instruction       Interpretation
80:FDA9   8   8   JSL $03C70B       ; Call the requested controller.
80:FDAD   8   8   RTS               ; Return to the slot scan.
```

### 80:FD59

Type 3 ID $33 supplies the dynamic request.

```asm
; Source    M   X   Instruction       Interpretation
80:FD59   8   8   JSL $039E84       ; Enter Raider Killer.
80:FD5D   8   8   RTS
```

### 03:9E84

Resolve the parent lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
03:9E84   8   8   LDX $01           ; Read lifecycle byte.
03:9E86   8   8   JMP ($9E89,X)     ; Its initial state reaches the room sequence.
```

### 03:9E8F

Find the parent's scanner-dependent action.

```asm
; Source    M   X   Instruction       Interpretation
03:9E8F   8   8   LDA #$7F
03:9E91   8   8   STA $1F4F         ; Keep the parent room flag set.
03:9E94   8   8   LDX $02
03:9E96   8   8   JMP ($9E99,X)     ; Action six selects $03:9FD3.
```

### 03:9FC9

Enter action six after the previous sequence.

```asm
; Source    M   X   Instruction       Interpretation
03:9FC9   8   8   LDA #$06
03:9FCB   8   8   STA $02           ; Select the scanner-dependent action.
03:9FCD   8   8   STZ $03           ; Start at substate zero.
03:9FCF   8   8   JML $00D859       ; Submit the parent.
```

### 03:9FD3

Parent action six dispatches a substate, then submits.

```asm
; Source    M   X   Instruction       Interpretation
03:9FD3   8   8   LDX $03
03:9FD5   8   8   JSR ($9FDC,X)     ; Select the parent request or acknowledgment check.
03:9FD8   8   8   JML $00D859       ; Common parent output.
```

### 03:9FE6

The dynamic child requires a positive scanner count and a free enemy slot.

```asm
; Source    M   X   Instruction       Interpretation
03:9FE6   8   8   LDA $1F59         ; Read the live count.
03:9FE9   8   8   BNE $03:9FEE      ; Nonzero requests the controller.
03:9FEB   8   8   JMP $A0AA         ; Bypass the repeat sequence at zero.
```

### 03:9FEE

Clear the wait flag before allocation.

```asm
; Source    M   X   Instruction       Interpretation
03:9FEE   8   8   STZ $1F58         ; No success guarantee accompanies this clear.
03:9FF1   8   8   JSL $00DAE5       ; Find a free type 3 header. Return with A8 and X16.
```

### 03:9FF5

Copy the current center on success, then advance the parent either way.

```asm
; Source    M   X   Instruction       Interpretation
03:9FF5   8  16   BNE $03:A00B      ; Nonzero means there is no record to write.
03:9FF7   8  16   INC $0000,X       ; Activate the selected slot.
03:9FFA   8  16   LDA #$43
03:9FFC   8  16   STA $000A,X       ; Set type 3 ID $43.
03:9FFF   8  16   REP #$20
03:A001  16  16   LDA $05
03:A003  16  16   STA $0005,X       ; Copy integer X.
03:A006  16  16   LDA $08
03:A008  16  16   STA $0008,X       ; Copy integer Y. No pointer or source byte is installed.
03:A00B  16  16   SEP #$30          ; Both paths resume with byte widths. Failure has A8 and success has A16.
03:A00D   8   8   LDA #$02
03:A00F   8   8   STA $03           ; Request the wait substate.
03:A011   8   8   RTS
```

### 03:A012

The parent waits only while the shared byte is set.

```asm
; Source    M   X   Instruction       Interpretation
03:A012   8   8   LDA $1F58         ; Sample the child signal.
03:A015   8   8   BNE $03:A031      ; Nonzero leaves the parent in this state.
03:A017   8   8   STZ $00C9         ; Clear the first control byte.
03:A01A   8   8   LDA #$10
03:A01C   8   8   STA $00CA         ; Restore the companion control.
03:A01F   8   8   LDA #$14
03:A021   8   8   STA $3C           ; Initialize the following sequence.
03:A023   8   8   LDA #$1F
03:A025   8   8   STA $3D           ; Start its descending counter.
03:A027   8   8   LDA #$79
03:A029   8   8   JSL $00851E       ; Send the control request.
03:A02D   8   8   LDA #$04
03:A02F   8   8   STA $03           ; Advance to parent substate four.
03:A031   8   8   RTS
```

### 03:A09F

The completed pass count is tested against the current scanner result.

```asm
; Source    M   X   Instruction       Interpretation
03:A09F   8   8   INC $3F           ; Increment completed passes.
03:A0A1   8   8   STZ $03           ; Reset parent substate for a possible new request.
03:A0A3   8   8   LDA $3F
03:A0A5   8   8   CMP $1F59         ; Compare with the live scanner count.
03:A0A8   8   8   BNE $03:A0AE      ; A difference leaves action six selected.
03:A0AA   8   8   LDA #$08
03:A0AC   8   8   STA $02           ; Equality advances to action eight.
03:A0AE   8   8   RTS
```

### 03:C70B

Three local lifecycle words.

```asm
; Source    M   X   Instruction       Interpretation
03:C70B   8   8   LDX $01           ; Byte A and X from the enemy dispatcher.
03:C70D   8   8   JMP ($C710,X)     ; Use offsets zero, two and four.
```

### 03:C716

Initialize the requested controller.

```asm
; Source    M   X   Instruction       Interpretation
03:C716   8   8   JSL $00DA22       ; Apply common defaults and select family $74 for ID $43.
03:C71A   8   8   STZ $12           ; Use output group zero.
03:C71C   8   8   LDA #$01
03:C71E   8   8   STA $2F           ; Set a local control flag.
03:C720   8   8   LDA #$0A
03:C722   8   8   JSL $08C690       ; Install sequence ten.
03:C726   8   8   LDA #$02
03:C728   8   8   STA $33           ; Fix the shared scanner variant to two.
03:C72A   8   8   STA $1F58         ; Signal an active introduction to the parent.
03:C72D   8   8   LDA #$18
03:C72F   8   8   STA $36           ; Start the first 24-visit interval.
03:C731   8   8   LDA #$07
03:C733   8   8   STA $37           ; Start the mask at seven.
03:C735   8   8   LDA #$02
03:C737   8   8   STA $01           ; Enter the active lifecycle.
03:C739   8   8   STZ $02           ; Begin the inbound phase.
03:C73B   8   8   STZ $03           ; Begin its first substate.
03:C73D   8   8   RTL
```

### 03:C73E

Three action offsets reuse only selected scanner routines.

```asm
; Source    M   X   Instruction       Interpretation
03:C73E   8   8   LDX $02           ; Read action.
03:C740   8   8   JMP ($C743,X)     ; Zero selects $C24E, two selects $C749 and four selects $C788.
```

### 03:C24E

Run one inbound substate before decrementing the interval.

```asm
; Source    M   X   Instruction       Interpretation
03:C24E   8   8   LDX $03
03:C250   8   8   JSR ($C271,X)     ; Select the shared inbound handler.
03:C253   8   8   DEC $36           ; Count one eligible visit.
03:C255   8   8   BNE $03:C266      ; Nonzero skips reload.
03:C257   8   8   LSR $37           ; Shift the mask through 7, 3, 1 and 0.
03:C259   8   8   BNE $03:C262      ; A nonzero mask restarts the interval.
03:C25B   8   8   LDA #$02
03:C25D   8   8   STA $02           ; At 72 visits select action two even if the inbound state is unfinished.
03:C25F   8   8   STZ $03           ; Reset substate.
03:C261   8   8   RTL
```

### 03:C262

Use the current mask to thin the output requests.

```asm
; Source    M   X   Instruction       Interpretation
03:C262   8   8   LDA #$18
03:C264   8   8   STA $36           ; Reload 24.
03:C266   8   8   LDA $09CC
03:C269   8   8   AND $37           ; Mask the global logic count.
03:C26B   8   8   BEQ $03:C261      ; Skip output if zero.
03:C26D   8   8   JML $00D859       ; Otherwise request camera-tested output.
```

### 03:C27D

Request four inbound records, starting with parameter seven.

```asm
; Source    M   X   Instruction       Interpretation
03:C27D   8   8   STZ $35           ; Reset the child count.
03:C27F   8   8   LDA #$03
03:C281   8   8   STA $0000         ; Start at index three.
03:C284   8   8   JSL $00DA7D       ; Find a free type 0 header. Retries can arrive with X16.
```

### 03:C288

Stop at the first failed request and wait for actual successes.

```asm
; Source    M   X   Instruction       Interpretation
03:C288   8  16   BNE $03:C29B      ; Allocation failure skips the remaining indices.
03:C28A   8  16   JSR $C5CC         ; Fill shared fields and increment owner count.
03:C28D   8  16   LDA $0000
03:C290   8  16   CLC
03:C291   8  16   ADC #$04          ; Bias the index by four.
03:C293   8  16   STA $000B,X       ; Store parameter 7, 6, 5 or 4.
03:C296   8  16   DEC $0000         ; Decrement the loop byte.
03:C299   8  16   BPL $03:C284      ; Try again while the index is nonnegative.
03:C29B   8  16   SEP #$10          ; Restore byte X.
03:C29D   8   8   LDA #$02
03:C29F   8   8   STA $03           ; Enter the first wait.
03:C2A1   8   8   RTS
```

### 03:C2A2

Wait for inbound arrivals.

```asm
; Source    M   X   Instruction       Interpretation
03:C2A2   8   8   LDA $35
03:C2A4   8   8   BNE $03:C2AA      ; Nonzero count waits.
03:C2A6   8   8   LDA #$04
03:C2A8   8   8   STA $03           ; Zero permits the second group on the next visit.
03:C2AA   8   8   RTS
```

### 03:C2AB

Start the second group.

```asm
; Source    M   X   Instruction       Interpretation
03:C2AB   8   8   STZ $35           ; Reset the count.
03:C2AD   8   8   LDA #$03
03:C2AF   8   8   STA $0000         ; Request indices three through zero.
03:C2B2   8   8   JSL $00DA7D       ; Request a type 0 slot. Retries retain X16.
```

### 03:C2B6

Use the low four parameter values for diagonal arrivals.

```asm
; Source    M   X   Instruction       Interpretation
03:C2B6   8  16   BNE $03:C2C6      ; Stop on allocation failure.
03:C2B8   8  16   JSR $C5CC         ; Initialize and link a helper.
03:C2BB   8  16   LDA $0000
03:C2BE   8  16   STA $000B,X       ; Store parameter 3, 2, 1 or 0.
03:C2C1   8  16   DEC $0000         ; Count down.
03:C2C4   8  16   BPL $03:C2B2      ; Continue while nonnegative.
03:C2C6   8  16   SEP #$10          ; Narrow the indexes.
03:C2C8   8   8   LDA #$06
03:C2CA   8   8   STA $03           ; Enter the second wait.
03:C2CC   8   8   RTS
```

### 03:C2CD

Release the waiting inbound helpers after both groups.

```asm
; Source    M   X   Instruction       Interpretation
03:C2CD   8   8   LDA $35
03:C2CF   8   8   BNE $03:C2E2      ; A nonzero count waits.
03:C2D1   8   8   LDA #$FF
03:C2D3   8   8   STA $35           ; Write $FF to signal the helpers.
03:C2D5   8   8   LDA $33
03:C2D7   8   8   CLC
03:C2D8   8   8   ADC #$04          ; Select variant plus four.
03:C2DA   8   8   JSL $08C690       ; For variant two select sequence six.
03:C2DE   8   8   LDA #$08
03:C2E0   8   8   STA $03           ; Enter the marker wait.
03:C2E2   8   8   RTS
```

### 03:C2E3

Use sequence completion to install the variant descriptor.

```asm
; Source    M   X   Instruction       Interpretation
03:C2E3   8   8   JSL $08C673       ; Advance once.
03:C2E7   8   8   LDA $0F
03:C2E9   8   8   BPL $03:C30F      ; If the high bit is clear leave this substate unchanged.
03:C2EB   8   8   LDA $33
03:C2ED   8   8   CLC
03:C2EE   8   8   ADC #$00
03:C2F0   8   8   JSL $08C690       ; Select the sequence matching the variant.
03:C2F4   8   8   REP #$20
03:C2F6  16   8   LDA $33
03:C2F8  16   8   AND #$00FF
03:C2FB  16   8   STA $0000         ; Save the zero-extended variant.
03:C2FE  16   8   ASL A
03:C2FF  16   8   ASL A
03:C300  16   8   CLC
03:C301  16   8   ADC $0000         ; Form five times the variant.
03:C304  16   8   ADC #$D46A        ; Add the descriptor base.
03:C307  16   8   STA $20           ; Store $D474 when the variant is two.
03:C309  16   8   SEP #$20
03:C30B   8   8   LDA #$0A
03:C30D   8   8   STA $03           ; Choose the no-op substate.
03:C30F   8   8   RTS               ; Also serves as the final inbound handler until the timer expires.
```

### 03:C749

The central sequence has a different substate table from the original scanner.

```asm
; Source    M   X   Instruction       Interpretation
03:C749   8   8   LDX $03
03:C74B   8   8   JSR ($C752,X)     ; Select six program-bank handlers.
03:C74E   8   8   JML $00D859       ; Request output after each handler.
```

### 03:C481

Gate the ordinary passes while preserving this controller's eligibility.

```asm
; Source    M   X   Instruction       Interpretation
03:C481   8   8   JSL $08DC64       ; Save or update player control state.
03:C485   8   8   LDA #$7F
03:C487   8   8   STA $1F25         ; Begin setting eight scheduler bytes to $7F.
03:C48A   8   8   STA $1F26
03:C48D   8   8   STA $1F27         ; Restrict enemy processing.
03:C490   8   8   STA $1F28         ; Restrict type 0 processing.
03:C493   8   8   STA $1F29
03:C496   8   8   STA $1F2A
03:C499   8   8   STA $1F2B
03:C49C   8   8   STA $1F2C         ; Last byte in the group.
03:C49F   8   8   LDA #$80
03:C4A1   8   8   STA $00           ; Change activation to $80 so the restricted pass still executes this actor.
03:C4A3   8   8   LDA #$01
03:C4A5   8   8   STA $09E6         ; Set player state offset +$0E to one.
03:C4A8   8   8   LDY #$80
03:C4AA   8   8   LDA #$FF
03:C4AC   8   8   JSL $0084FB       ; Issue a control request without inspecting its payload.
03:C4B0   8   8   LDA #$02
03:C4B2   8   8   STA $03           ; Advance to control setup.
03:C4B4   8   8   RTS
```

### 03:C4DF

Initialize the three control bytes and the associated mode.

```asm
; Source    M   X   Instruction       Interpretation
03:C4DF   8   8   STZ $00C9         ; Reset the first mode byte.
03:C4E2   8   8   LDA #$83
03:C4E4   8   8   STA $00CA         ; Set its companion to $83.
03:C4E7   8   8   STZ $00CB         ; Clear all three levels.
03:C4EA   8   8   STZ $00CC
03:C4ED   8   8   STZ $00CD         ; Clear the final one.
03:C4F0   8   8   LDA #$04
03:C4F2   8   8   STA $03           ; Select the upward ramp.
03:C4F4   8   8   RTS
```

### 03:C4F5

Advance the three levels to sixteen.

```asm
; Source    M   X   Instruction       Interpretation
03:C4F5   8   8   LDA $00CB
03:C4F8   8   8   INC A             ; Increment the common value once.
03:C4F9   8   8   STA $00CB         ; Store it to the three controls.
03:C4FC   8   8   STA $00CC
03:C4FF   8   8   STA $00CD
03:C502   8   8   CMP #$10
03:C504   8   8   BNE $03:C517      ; Continue until the value is exactly 16.
03:C506   8   8   LDA #$3C
03:C508   8   8   STA $34           ; Start a 60-visit hold.
03:C50A   8   8   LDA $33
03:C50C   8   8   CLC
03:C50D   8   8   ADC #$07          ; Variant plus seven gives nine.
03:C50F   8   8   JSL $08C690       ; Select sequence nine.
03:C513   8   8   LDA #$06
03:C515   8   8   STA $03           ; Advance to the custom hold.
03:C517   8   8   RTS
```

### 03:C75E

Hold without incrementing the scanner count.

```asm
; Source    M   X   Instruction       Interpretation
03:C75E   8   8   JSL $08C673       ; Advance once.
03:C762   8   8   JSR $C5FA         ; Consume the local marker when set.
03:C765   8   8   DEC $34           ; Decrement the 60-count hold.
03:C767   8   8   BNE $03:C76D      ; Nonzero remains in the hold.
03:C769   8   8   LDA #$08
03:C76B   8   8   STA $03           ; Enter the reverse ramp.
03:C76D   8   8   RTS
```

### 03:C5FA

The marker helper masks the high bit before testing.

```asm
; Source    M   X   Instruction       Interpretation
03:C5FA   8   8   LDA $0F
03:C5FC   8   8   AND #$7F          ; Keep the low seven flag bits.
03:C5FE   8   8   BEQ $03:C608      ; No low flag returns immediately.
03:C600   8   8   STZ $0F           ; Clear the whole flag byte on a low marker.
03:C602   8   8   LDA #$75
03:C604   8   8   JSL $00851E       ; Send one request. No audio data is inspected.
03:C608   8   8   RTS
```

### 03:C533

Count down to zero, then restore ordinary scheduling before acknowledgment.

```asm
; Source    M   X   Instruction       Interpretation
03:C533   8   8   LDA $00CB
03:C536   8   8   DEC A             ; Decrement the common value.
03:C537   8   8   STA $00CB         ; Mirror it to the three controls.
03:C53A   8   8   STA $00CC
03:C53D   8   8   STA $00CD
03:C540   8   8   BNE $03:C57A      ; Continue until zero.
03:C542   8   8   STZ $00C9         ; Clear the mode bytes.
03:C545   8   8   STZ $00CA
03:C548   8   8   JSL $08DC9C       ; Restore player control state.
03:C54C   8   8   STZ $1F25         ; Begin clearing all eight gates.
03:C54F   8   8   STZ $1F26
03:C552   8   8   STZ $1F27         ; Return enemy processing to ordinary mode.
03:C555   8   8   STZ $1F28         ; Reenable ordinary type 0 visits.
03:C558   8   8   STZ $1F29
03:C55B   8   8   STZ $1F2A
03:C55E   8   8   STZ $1F2B
03:C561   8   8   STZ $1F2C         ; Last gate clear.
03:C564   8   8   LDA #$01
03:C566   8   8   STA $00           ; Change the activation byte back to one.
03:C568   8   8   LDY #$FF
03:C56A   8   8   LDA #$FE
03:C56C   8   8   JSL $0084FB       ; Send a control request.
03:C570   8   8   LDA #$15
03:C572   8   8   JSL $08C690       ; Install sequence 21.
03:C576   8   8   LDA #$0A
03:C578   8   8   STA $03           ; Enter the final marker wait.
03:C57A   8   8   RTS
```

### 03:C76E

Acknowledge only when the post-advance terminal bit is set.

```asm
; Source    M   X   Instruction       Interpretation
03:C76E   8   8   JSL $08C673       ; Advance sequence 21.
03:C772   8   8   LDA $0F
03:C774   8   8   BPL $03:C787      ; A clear high bit keeps the parent waiting.
03:C776   8   8   STZ $1F58         ; Release the parent signal before requesting any outgoing helpers.
03:C779   8   8   LDA #$20
03:C77B   8   8   STA $36           ; Set 32 visits.
03:C77D   8   8   LDA #$03
03:C77F   8   8   STA $37           ; Start departure mask three.
03:C781   8   8   LDA #$04
03:C783   8   8   STA $02           ; Switch to action four.
03:C785   8   8   STZ $03           ; Reset substate.
03:C787   8   8   RTS
```

### 03:C788

Use a dedicated three-word departure table.

```asm
; Source    M   X   Instruction       Interpretation
03:C788   8   8   LDX $03
03:C78A   8   8   JSR ($C790,X)     ; Select the outgoing phase.
03:C78D   8   8   JMP $C3E1         ; Run its independent lifetime after each substate.
```

### 03:C433

Request outgoing children in descending order.

```asm
; Source    M   X   Instruction       Interpretation
03:C433   8   8   STZ $35           ; Clear the owner count.
03:C435   8   8   LDA #$07
03:C437   8   8   STA $0000         ; Start at index seven.
03:C43A   8   8   JSL $00DA7D       ; Request a type 0 slot. Retries enter with X16.
```

### 03:C43E

Failure skips all lower indices.

```asm
; Source    M   X   Instruction       Interpretation
03:C43E   8  16   BNE $03:C450      ; The first failed request ends allocation.
03:C440   8  16   JSR $C5CC         ; Populate the child with a back link.
03:C443   8  16   LDA $0000
03:C446   8  16   ORA #$80          ; Mark an outgoing parameter.
03:C448   8  16   STA $000B,X       ; Store $87 through $80 in that order.
03:C44B   8  16   DEC $0000         ; Decrement the index.
03:C44E   8  16   BPL $03:C43A      ; Repeat while nonnegative.
03:C450   8  16   SEP #$10          ; Restore byte indexes.
03:C452   8   8   LDA #$0A
03:C454   8   8   JSL $08C690       ; Set sequence ten.
03:C458   8   8   LDA #$02
03:C45A   8   8   STA $03           ; Start the count test.
03:C45C   8   8   RTS
```

### 03:C45D

Only equality with four releases the waiting outer group.

```asm
; Source    M   X   Instruction       Interpretation
03:C45D   8   8   LDA $35
03:C45F   8   8   CMP #$04          ; Compare the count with four.
03:C461   8   8   BNE $03:C46B      ; Any difference returns.
03:C463   8   8   LDA #$FF
03:C465   8   8   STA $35           ; Write $FF so signed child tests allow movement.
03:C467   8   8   LDA #$04
03:C469   8   8   STA $03           ; Select the no-op substate.
03:C46B   8   8   RTS               ; This RTS is the third direct table target.
```

### 03:C3E1

Two 32-visit intervals end independently of the helper count.

```asm
; Source    M   X   Instruction       Interpretation
03:C3E1   8   8   DEC $36           ; Decrement after the current substate.
03:C3E3   8   8   BNE $03:C3F1      ; Nonzero goes to the mask check.
03:C3E5   8   8   LDA $37
03:C3E7   8   8   BMI $03:C407      ; A second expiry with the sign bit set schedules retirement.
03:C3E9   8   8   ORA #$80          ; Mark the second interval.
03:C3EB   8   8   STA $37
03:C3ED   8   8   LDA #$20
03:C3EF   8   8   STA $36           ; Reload 32.
03:C3F1   8   8   LDA $37
03:C3F3   8   8   BMI $03:C3FC      ; Negative mask uses inverted output gating.
03:C3F5   8   8   AND $09CC         ; During the first interval test the two low global tick bits.
03:C3F8   8   8   BEQ $03:C40B      ; Zero skips output.
03:C3FA   8   8   BRA $03:C403      ; Otherwise submit.
```

### 03:C3FC

Invert the periodic test during the second interval.

```asm
; Source    M   X   Instruction       Interpretation
03:C3FC   8   8   AND #$0F          ; Keep four low mask bits.
03:C3FE   8   8   AND $09CC
03:C401   8   8   BNE $03:C40B      ; A nonzero masked tick skips output.
03:C403   8   8   JML $00D859       ; Submit the actor.
```

### 03:C407

Schedule the local retirement path.

```asm
; Source    M   X   Instruction       Interpretation
03:C407   8   8   LDA #$04
03:C409   8   8   STA $01           ; Select lifecycle four without releasing the slot until the following dispatch.
03:C40B   8   8   RTL               ; Also returns from a skipped output request.
```

### 03:C592

The level scanner and its transient relative share this tail.

```asm
; Source    M   X   Instruction       Interpretation
03:C592   8   8   JML $00DB5C       ; Clear selected header words without writing a marker status or checking child ownership.
```

### 03:C5CC

Initialize one linked type 0 record with X16 supplied by the allocator.

```asm
; Source    M   X   Instruction       Interpretation
03:C5CC   8  16   INC $35           ; Count only successful requests.
03:C5CE   8  16   INC $0000,X       ; Activate the selected record.
03:C5D1   8  16   LDA #$14
03:C5D3   8  16   STA $000A,X       ; Install type 0 ID $14.
03:C5D6   8  16   LDA $18
03:C5D8   8  16   STA $0018,X       ; Copy the source property.
03:C5DB   8  16   LDA $16
03:C5DD   8  16   STA $0016,X       ; Copy family $74.
03:C5E0   8  16   LDA $11
03:C5E2   8  16   AND #$BF          ; Clear bit 6 of the inherited attributes.
03:C5E4   8  16   STA $0011,X       ; Save in the child.
03:C5E7   8  16   REP #$20
03:C5E9  16  16   LDA $05
03:C5EB  16  16   STA $0029,X       ; Store center X at child +$29.
03:C5EE  16  16   LDA $08
03:C5F0  16  16   STA $002B,X       ; Store center Y at child +$2B.
03:C5F3  16  16   TDC               ; Capture the controller's direct page.
03:C5F4  16  16   STA $002D,X       ; Save the raw owner address at +$2D.
03:C5F7  16  16   SEP #$20          ; Return A8 while retaining X16.
03:C5F9   8  16   RTS
```

### 80:CFF1

Ordinary type 0 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:CFF1   8   8   REP #$20
80:CFF3  16   8   LDA $05
80:CFF5  16   8   STA $22           ; Save integer X.
80:CFF7  16   8   LDA $08
80:CFF9  16   8   STA $24           ; Save integer Y.
80:CFFB  16   8   SEP #$20          ; Narrow A. Restricted callers can already have byte A.
80:CFFD   8   8   LDA #$80
80:CFFF   8   8   TRB $0E           ; Remove the high output bit.
80:D001   8   8   LDA $0A           ; Read type 0 ID.
80:D003   8   8   ASL A             ; Double it.
80:D004   8   8   TAX
80:D005   8   8   JMP ($F59A,X)     ; ID $14 resolves at $80:F5C2.
```

### 80:F630

Type 0 child bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F630   8   8   JSL $03C609       ; Enter the linked child with byte A and indexes.
80:F634   8   8   RTS
```

### 03:C609

Three type 0 lifecycle states.

```asm
; Source    M   X   Instruction       Interpretation
03:C609   8   8   LDX $01           ; Read child state.
03:C60B   8   8   JMP ($C60E,X)     ; Offsets zero, two and four.
```

### 03:C614

Positive parameters begin 264 pixels from the center on one or both axes.

```asm
; Source    M   X   Instruction       Interpretation
03:C614   8   8   LDA $0B
03:C616   8   8   BMI $03:C638      ; High bit selects the outgoing setup.
03:C618   8   8   ASL A
03:C619   8   8   ASL A
03:C61A   8   8   TAX               ; Four-byte table index.
03:C61B   8   8   REP #$21          ; Widen A and clear carry.
03:C61D  16   8   LDA $29
03:C61F  16   8   ADC $D491,X       ; Add a signed horizontal offset.
03:C622  16   8   STA $05           ; Set integer X.
03:C624  16   8   LDA $2B
03:C626  16   8   CLC
03:C627  16   8   ADC $D493,X       ; Add signed vertical offset.
03:C62A  16   8   STA $08           ; Set integer Y.
03:C62C  16   8   LDA $D4B1,X       ; Read signed fixed-point X speed.
03:C62F  16   8   STA $1A           ; Install X speed.
03:C631  16   8   LDA $D4B3,X       ; Read upward speed.
03:C634  16   8   STA $1C           ; Install upward speed.
03:C636  16   8   BRA $03:C651      ; Join common setup.
```

### 03:C638

Outgoing children start at the center and use the opposite velocities.

```asm
; Source    M   X   Instruction       Interpretation
03:C638   8   8   AND #$7F          ; Strip the high parameter bit.
03:C63A   8   8   ASL A
03:C63B   8   8   ASL A
03:C63C   8   8   TAX               ; Multiply by four for the speed pair.
03:C63D   8   8   REP #$20
03:C63F  16   8   LDA $29
03:C641  16   8   STA $05           ; Store center X.
03:C643  16   8   LDA $2B
03:C645  16   8   STA $08           ; Store center Y.
03:C647  16   8   LDA $D4D1,X       ; Read outgoing horizontal speed.
03:C64A  16   8   STA $1A           ; Install the first component.
03:C64C  16   8   LDA $D4D3,X       ; Read outgoing upward speed.
03:C64F  16   8   STA $1C           ; Install the second component.
03:C651  16   8   SEP #$20
03:C653   8   8   STZ $12           ; Select group zero.
03:C655   8   8   STZ $1F           ; Clear both acceleration bytes.
03:C657   8   8   STZ $1E
03:C659   8   8   LDA $0B
03:C65B   8   8   AND #$7F          ; Use the low seven bits for the sequence.
03:C65D   8   8   CLC
03:C65E   8   8   ADC #$0B          ; Add eleven.
03:C660   8   8   JSL $08C690       ; Select sequences eleven through eighteen.
03:C664   8   8   LDA #$02
03:C666   8   8   STA $01           ; Activate child update state.
03:C668   8   8   STZ $02           ; Clear the child phase.
03:C66A   8   8   JML $00D859       ; Submit before the first movement.
```

### 03:C66E

Split inbound and outgoing visits.

```asm
; Source    M   X   Instruction       Interpretation
03:C66E   8   8   LDA $0B
03:C670   8   8   BMI $03:C6B4      ; High parameter goes to outgoing logic.
03:C672   8   8   LDX $02
03:C674   8   8   JSR ($C67B,X)     ; Dispatch the inbound phase.
03:C677   8   8   JML $00D859       ; Request output even while waiting.
```

### 03:C67F

Check integer equality before taking a step.

```asm
; Source    M   X   Instruction       Interpretation
03:C67F   8   8   REP #$20
03:C681  16   8   LDA $05
03:C683  16   8   CMP $29           ; Compare X against the target.
03:C685  16   8   BNE $03:C68D      ; If different, move.
03:C687  16   8   LDA $08
03:C689  16   8   CMP $2B           ; Compare Y against the target.
03:C68B  16   8   BEQ $03:C694      ; Both equal means arrival.
03:C68D  16   8   SEP #$20
03:C68F   8   8   JSL $00D9AF       ; Add X and subtract upward Y at 12 pixels per nonzero axis.
03:C693   8   8   RTS
```

### 03:C694

Decrement the controller's count exactly once on arrival.

```asm
; Source    M   X   Instruction       Interpretation
03:C694  16   8   SEP #$20          ; Restore byte A after the word comparisons.
03:C696   8   8   LDA #$02
03:C698   8   8   STA $02           ; Select wait.
03:C69A   8   8   REP #$10
03:C69C   8  16   LDX $2D           ; Dereference the back link.
03:C69E   8  16   DEC $0035,X       ; Decrement the byte at owner +$35.
03:C6A1   8  16   SEP #$10          ; Restore byte indexes.
03:C6A3   8   8   RTS
```

### 03:C6A4

Wait for the sign bit on the owner's shared byte.

```asm
; Source    M   X   Instruction       Interpretation
03:C6A4   8   8   REP #$10
03:C6A6   8  16   LDX $2D           ; Use the stored raw address.
03:C6A8   8  16   LDA $0035,X       ; Read owner count without an ID check.
03:C6AB   8  16   SEP #$10
03:C6AD   8   8   BPL $03:C6B3      ; Nonnegative keeps waiting.
03:C6AF   8   8   LDA #$04
03:C6B1   8   8   STA $01           ; Negative schedules cleanup.
03:C6B3   8   8   RTS
```

### 03:C6B4

The first four requested outgoing records wait for a negative byte.

```asm
; Source    M   X   Instruction       Interpretation
03:C6B4   8   8   CMP #$84          ; A still holds the complete parameter.
03:C6B6   8   8   BCC $03:C6CD      ; Values $80 through $83 can move now.
03:C6B8   8   8   LDA $02
03:C6BA   8   8   BNE $03:C6CD      ; A released high member can move on its next visit.
03:C6BC   8   8   REP #$10
03:C6BE   8  16   LDX $2D           ; Load the back link.
03:C6C0   8  16   LDA $0035,X       ; Read the byte at owner +$35.
03:C6C3   8  16   SEP #$10
03:C6C5   8   8   BPL $03:C6C9      ; Wait while the sign bit is clear.
03:C6C7   8   8   INC $02           ; Latch permission without moving yet.
03:C6C9   8   8   JML $00D859       ; This visit ends with output only.
```

### 03:C6CD

Outgoing motion precedes the narrow retirement check.

```asm
; Source    M   X   Instruction       Interpretation
03:C6CD   8   8   JSL $00D9AF       ; Integrate the stored velocities.
03:C6D1   8   8   REP #$20
03:C6D3  16   8   LDA $05
03:C6D5  16   8   SEC
03:C6D6  16   8   SBC $1E5D         ; Subtract camera X.
03:C6D9  16   8   CLC
03:C6DA  16   8   ADC #$0020
03:C6DD  16   8   CMP #$0140
03:C6E0  16   8   BCS $03:C6F1      ; After bias 32, an unsigned value at least 320 is outside.
03:C6E2  16   8   LDA $08
03:C6E4  16   8   SEC
03:C6E5  16   8   SBC $1E60         ; Subtract camera Y.
03:C6E8  16   8   CLC
03:C6E9  16   8   ADC #$0010
03:C6EC  16   8   CMP #$0100
03:C6EF  16   8   BCC $03:C701      ; After bias 16, a value below 256 remains inside.
03:C6F1  16   8   SEP #$20          ; Narrow A for the owner update.
03:C6F3   8   8   REP #$10
03:C6F5   8  16   LDX $2D           ; Load the owner address.
03:C6F7   8  16   DEC $0035,X       ; Decrement owner +$35 without checking its lifecycle.
03:C6FA   8  16   SEP #$10
03:C6FC   8   8   LDA #$04
03:C6FE   8   8   STA $01           ; Schedule child cleanup.
03:C700   8   8   RTL
```

### 03:C701

Retain an outgoing child while inside the camera window.

```asm
; Source    M   X   Instruction       Interpretation
03:C701  16   8   SEP #$20          ; Restore byte A.
03:C703   8   8   JML $00D859       ; Submit without touching the owner.
```

### 03:C707

Final child cleanup.

```asm
; Source    M   X   Instruction       Interpretation
03:C707   8   8   JML $00DB5C       ; Release only this slot's selected words.
```

### 80:CED7

Type 0 scheduling precedes type 3 on this scene path.

```asm
; Source    M   X   Instruction       Interpretation
80:CED7   8   8   LDX $1F28         ; Read the type 0 gate.
80:CEDA   8   8   BEQ $80:CEE1      ; Clear means ordinary.
80:CEDC   8   8   JSR $CFC3         ; Restricted type 0 pass.
80:CEDF   8   8   BRA $80:CEE4      ; Rejoin before the enemy gate.
```

### 80:CEE1

Select an enemy scan after type 0 work.

```asm
; Source    M   X   Instruction       Interpretation
80:CEE1   8   8   JSR $CFA1         ; Run ordinary type 0 visits.
80:CEE4   8   8   LDA $1F27         ; Check the enemy gate.
80:CEE7   8   8   BEQ $80:CEEE      ; Clear selects the ordinary scan.
80:CEE9   8   8   JSR $D1E3         ; Restricted enemy scan.
80:CEEC   8   8   BRA $80:CEF1      ; Bypass ordinary enemy processing.
```

### 80:CEEE

Ordinary enemy update.

```asm
; Source    M   X   Instruction       Interpretation
80:CEEE   8   8   JSR $D1C1         ; A type 0 child allocated here missed the earlier scan on this path.
```

### 80:D1C1

Scan fifteen type 3 records in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18        ; Begin at $0D18.
80:D1C6  16   8   TCD               ; Select the direct page.
80:D1C7  16   8   SEP #$30
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0      ; Skip inactive records.
80:D1CD   8   8   JSR $D211         ; Visit the body.
80:D1D0   8   8   LDA $1F27
80:D1D3   8   8   BNE $80:D1FE      ; A newly asserted gate can switch the continuation.
80:D1D5   8   8   REP #$21
80:D1D7  16   8   TDC
80:D1D8  16   8   ADC #$0040        ; Add $40 bytes.
80:D1DB  16   8   CMP #$10D8
80:D1DE  16   8   BCC $80:D1C6      ; Stop before $10D8.
80:D1E0  16   8   SEP #$30
80:D1E2   8   8   RTS
```

### 80:D1E3

The special activation byte matters while the gates are set.

```asm
; Source    M   X   Instruction       Interpretation
80:D1E3   8   8   REP #$20
80:D1E5  16   8   LDA #$0D18        ; Start at the same base.
80:D1E8  16   8   TCD
80:D1E9  16   8   SEP #$30
80:D1EB   8   8   LDA $00
80:D1ED   8   8   BEQ $80:D1FE      ; Skip empty slots.
80:D1EF   8   8   BPL $80:D1F6      ; A positive activation byte bypasses ordinary control.
80:D1F1   8   8   JSR $D21B         ; A negative byte runs the controller.
80:D1F4   8   8   BRA $80:D1FE      ; Recheck the gate.
```

### 80:D1F6

Rejoin the ordinary loop as soon as the gate is clear.

```asm
; Source    M   X   Instruction       Interpretation
80:D1F6   8   8   LDA $0E
80:D1F8   8   8   BPL $80:D1FE      ; Skip if there is no output flag.
80:D1FA   8   8   JSL $00D834       ; Output-only service.
80:D1FE   8   8   LDA $1F27         ; Reload the gate.
80:D201   8   8   BEQ $80:D1D0      ; A clear byte resumes the ordinary continuation.
80:D203   8   8   REP #$21
80:D205  16   8   TDC
80:D206  16   8   ADC #$0040        ; Otherwise advance by one enemy record.
80:D209  16   8   CMP #$10D8
80:D20C  16   8   BCC $80:D1E8      ; Continue until the exclusive end.
80:D20E  16   8   SEP #$30
80:D210   8   8   RTS
```

### 00:DA7D

Find one of sixteen 48-byte type 0 slots.

```asm
; Source    M   X   Instruction       Interpretation
00:DA7D   8   8   REP #$30
00:DA7F  16  16   LDX #$1518        ; Start at $1518.
00:DA82  16  16   LDA $0000,X
00:DA85  16  16   BEQ $00:DAFF      ; A free leading word returns success.
00:DA87  16  16   TXA
00:DA88  16  16   CLC
00:DA89  16  16   ADC #$0030        ; Advance $30.
00:DA8C  16  16   TAX
00:DA8D  16  16   CPX #$1818
00:DA90  16  16   BCC $00:DA82      ; Repeat below $1818.
00:DA92  16  16   SEP #$20
00:DA94   8  16   LDA #$01          ; Failure returns nonzero in byte A and leaves X16.
00:DA96   8  16   RTL
```

### 00:DAE5

Request a type 3 slot independently of the child pool.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8   8   REP #$30
00:DAE7  16  16   LDX #$0D18        ; Begin at $0D18.
00:DAEA  16  16   LDA $0000,X
00:DAED  16  16   BEQ $00:DAFF      ; Return on the first zero header.
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040        ; Advance $40.
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8
00:DAF8  16  16   BCC $00:DAEA      ; Continue below $10D8.
00:DAFA  16  16   SEP #$20
00:DAFC   8  16   LDA #$01          ; Return failure.
00:DAFE   8  16   RTL
```

### 00:DAFF

The two allocators share the successful return.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z and byte A. Keep the slot address in word X.
00:DB01   8  16   RTL
```

### 00:DB5C

Local release preserves the saved owner byte at +$35.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear activation and lifecycle.
00:DB60  16   8   STZ $02           ; Clear both action bytes.
00:DB62  16   8   STZ $0E           ; Clear activity and flags.
00:DB64  16   8   SEP #$20          ; Return byte A.
00:DB66   8   8   RTL
```

### 03:C46C

Comparison with the placed scanner's central dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:C46C   8   8   LDX $03
03:C46E   8   8   JSR ($C475,X)     ; ID $3D uses its own table, unlike ID $43 at $C74B.
03:C471   8   8   JML $00D859       ; Submit after the handler.
```

### 03:C518

The original scanner increments the shared count where $43 deliberately omits this step.

```asm
; Source    M   X   Instruction       Interpretation
03:C518   8   8   JSL $08C673       ; Advance the scan.
03:C51C   8   8   JSR $C5FA         ; Consume a pending marker.
03:C51F   8   8   DEC $34           ; Count down.
03:C521   8   8   BNE $03:C532      ; Wait until zero.
03:C523   8   8   LDA $1F59         ; Read the shared count.
03:C526   8   8   CMP #$03
03:C528   8   8   BEQ $03:C52E      ; Exactly three suppresses another increment.
03:C52A   8   8   INC A
03:C52B   8   8   STA $1F59         ; Store the incremented value.
03:C52E   8   8   LDA #$08
03:C530   8   8   STA $03           ; Select the reverse ramp.
03:C532   8   8   RTS
```

### 03:C1FA

Only the first placed scanner stage resets the count in this setup.

```asm
; Source    M   X   Instruction       Interpretation
03:C1FA   8   8   JSL $00DA22       ; Common enemy setup.
03:C1FE   8   8   STZ $12
03:C200   8   8   LDA #$01
03:C202   8   8   STA $2F
03:C204   8   8   LDA $0B           ; Read scanner parameter.
03:C206   8   8   ASL A
03:C207   8   8   TAX
03:C208   8   8   ASL A
03:C209   8   8   TAY
03:C20A   8   8   REP #$20
03:C20C  16   8   LDA $D48B,X
03:C20F  16   8   STA $3C           ; Save the stage-specific threshold.
03:C211  16   8   LDA $D479,Y
03:C214  16   8   STA $05           ; Install X.
03:C216  16   8   LDA $D47B,Y
03:C219  16   8   STA $08           ; Install Y.
03:C21B  16   8   SEP #$20
03:C21D   8   8   LDA $0B
03:C21F   8   8   BNE $03:C226      ; A nonzero parameter skips both clears.
03:C221   8   8   STZ $33           ; Reset scanner variant.
03:C223   8   8   STZ $1F59         ; Clear the scanner count.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/bosses/X2.md`
- `docs/enemies/common-enemy-roster.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp.Enemies.X2/Roster.cs`
- `XSharp.Bosses.X2/Module.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/05.xlevel`
- `tools/parity/test_x2_scanner_route.py`

## Open questions

- None of 550 type 3 rows in the thirteen X2 stage streams places $43. Stage $05 indices 78 and 97 place $3D at (4240,1608) and $33 at (5824,1460) respectively, both parameter zero. These rows match the packaged original_object entries. Stage $00 index 10 instead uses type 1 ID $43, whose directory word $80:F6D9 and bridge $80:F826 lead to $2A:F298. Stores of $43 at $2A:F4FE and $2A:F51F also follow the type 1 allocator. They do not establish another type 3 producer.
- test_x2_scanner_route.py starts the repeated-intro request with one capture and compares enemy slot order. With the child after the parent, $03:C72A raises $1F58 on request visit zero and $03:C776 clears it on visit 184 after the parent's poll. If the free slot was earlier, first dispatch is on visit one before the parent. Release is also one visit later, before the poll. Both normal orders let the parent advance on visit 185. A full table with nonzero routine words and zero status forces allocation failure. Then the parent advances on visit one, having cleared $1F58 before the failed request.
- Conditional timing with the controller initialization numbered zero and one eligible invocation per visit, no external modifications and the type 0 scan before type 3. With eight free helper slots the inbound groups start on visits 1 and 26. Their members initialize one visit later, make 22 integer steps of 12 pixels on each nonzero axis and report on the next test. The controller sees completion at 25 and 50. Sequence 6 reaches bit 7 after 18 advances at visit 68. The 72-visit phase limit does not wait for completion.
- In that schedule, visits 73 and 74 install the scheduler gates and zero the three control bytes. Visits 75 through 90 raise them to 16. Visits 91 through 150 use the 60-count hold. The three bytes reach zero at 166 and restore the ordinary gates. Sequence 21 reaches its terminal flag after 18 advances at 184, clearing $1F58. Outgoing allocation starts at 185. The controller schedules its own release at 248 and clears its slot at 249. These are controller visits, not measured display frames.
- An exact comparison against four is important. With eight outgoing slots, parameters $83 through $80 move first. For a stationary relative center (192,164), integer speeds and one ordinary scan per visit, a static counter walk reaches four at visit 202. The waiting group observes the negative release byte at 203, moves from 204 and clears by 223. With exactly four successes only the waiting group exists and the signal comes on visit 186. With one to three successes all records wait, none decrements the count and the comparison cannot succeed without another writer. The owner still expires. These children can outlive it and poll the same slot after reuse. Actual pool pressure and any later external clear are unverified.
- The X2 encounter inventory lists Raider Killer as missing. The registration and fallback sources reviewed do not identify a controller for this $43 sequence. On the stage 05 CP1 route in x2-actor-3d both children use $0D58 with +$0B still seven. They initialize at t2231 and 2545, leave the hold on 2381 and 2695, clear $1F58 on 2415 and 2729 and release the slot on 2480 and 2794. The $1F59 capture count remains two throughout. This establishes CPU order for that route. Presentation and other concurrent scripts are outside this test.

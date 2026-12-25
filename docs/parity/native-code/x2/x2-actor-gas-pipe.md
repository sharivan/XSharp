# X2 — Gas Pipe ignition and first-overlap priority

X2 USA dispatches enemy $30 at $02:CB2F. The reviewed 330-byte source range starts at its initializer and also spans the separate $6A controller. Only $30 alternates timed gas with queued ignition. On each eligible gas update the first overlapping slot ends the search. Ignition requires that slot to be $1F with +$3B set. GasPipe.cs instead searches live Morguns with Any, so an earlier occupied slot can change the result. Morgun marker $0D also exposes a zero-height overlap case rejected in C#. Packaged level 04 lists sixteen $30 pipes and six $1F actors, and level 10 lists two $6A placements. Those counts establish placement data only.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy slot | +$00 | 1 | Nonzero occupancy. Slots are $40 bytes apart. | `00:D1C9`, `08:D7F7`, `00:DB5E` |
| Pipe slot | +$01 | 1 | Lifetime byte index 0 setup, 2 active, 4 deferred release. Both IDs share the release routine. | `02:CB2F`, `02:CC70`, `02:CB5E`, `02:CC1D`, `02:CC55` |
| Pipe slot | +$02 | 1 | Inner byte index. Under +$33=0 the values 0 and 2 mean delay and emission. Under +$33=2 the values 0, 2 and 4 mean ignite, burn and close. | `02:CB65`, `02:CB7E`, `02:CBA5`, `02:CBBD`, `02:CBE1`, `02:CBF8`, `02:CC16` |
| Enemy slot | +$05 | 2 | Integer X in pixels for the caller and candidate. Fractional bytes are excluded. | `08:D878`, `08:D884`, `00:D816` |
| Enemy slot | +$08 | 2 | Integer Y in pixels for overlap and camera checks. | `08:D87E`, `08:D889`, `00:D825` |
| Enemy slot | +$0A | 1 | ID indexes the global word table after doubling. The scanner returns the first hit's ID in A. | `00:D221`, `08:D807`, `02:CB8B` |
| Pipe slot | +$0B | 1 | Subtype merged into +$11. Packaged level 04 has eight of each value $00 and $40 for ID $30. | `02:CC60` |
| Pipe slot | +$0C | 2 | Optional offset of the event row in bank $7E, cleared for reuse through its status byte on release. | `00:DB4F`, `00:DB58` |
| Pipe slot | +$0E | 1 | Prior presentation state. $81 can become 1 on ordinary slot dispatch and still pass the scanner. Zero suppresses scanning until refreshed. | `00:D21F`, `00:D87B`, `00:D882`, `08:D7E3`, `08:D758` |
| Pipe slot | +$0F | 1 | Pulse event in bits 0..6 on the burn script. Bit 7 terminates closing. | `02:CC75`, `02:CC81`, `02:CC03` |
| Enemy slot | +$11 | 1 | Bit 6 selects reflected horizontal offsets in contact geometry. | `02:CC62`, `08:D890`, `08:D896`, `08:D8CB` |
| Pipe slot | +$20 | 2 | Bank-$06 descriptor word. Gas $CDD8 has center offset (+4,0) and radii (19,12). Fire $CDDD has (+1,0) and (20,8), before reflection. | `02:CB46`, `02:CBDB`, `02:CC0C`, `02:CC34`, `08:D866`, `08:D89E` |
| Pipe slot | +$26 | 1 | Strength 2 for timed gas and 4 for continuous fire. The timed controller gates player checks by branch. C# changes ContactDamage between 0 and 2. | `02:CB3F`, `02:CC2D`, `02:CBFA` |
| Pipe slot | +$27 | 1 | Initialized to 1. Gas probes remove bit 7 and stop if the resulting byte is zero. | `02:CC66`, `08:D7D7`, `08:D7DB` |
| Enemy slot | +$30 | 1 | Nonzero excludes the caller or candidate from this scan. | `00:DA44`, `08:D7DF`, `08:D7FC` |
| Pipe slot | +$33 | 1 | Even byte offset for wait/gas (0) or burn/close (2). Queuing ignition leaves the gas descriptor intact until the next update. | `02:CB4E`, `02:CB57`, `02:CBA3`, `02:CC10` |
| Pipe slot | +$34 | 1 | Predecremented update count. Initial wait 30, gas 240, regular burn 90, subsequent wait 120. Closing tests a script marker. | `02:CB4C`, `02:CB6E`, `02:CB74`, `02:CB81`, `02:CBB8`, `02:CBCE`, `02:CBEC`, `02:CC14` |
| WRAM | $09CC | 1 | Low two bits gate gas advancement and presentation after collision processing. | `02:CBA7`, `02:CBAA` |
| WRAM scratch | $0000 | 2 | Overwritten during geometry. On success the scanner stores the selected slot here for the caller's subsequent +$3B read. | `08:D7ED`, `08:D80A`, `02:CB91` |
| Morgun slot | +$3B | 1 | Zero while the body is installed, 1 after flame publication. A pipe tests the current stored value. Depending on slot order, this may precede Morgun's update for the frame. | `02:BC62`, `02:BC87`, `02:CB94` |
| Morgun slot | +$20 | 2 | Descriptor changes from body ($C805 + 10 times low nibble) to flame ($C84B + 5 times high nibble). The selector byte comes from $06:C7F7 indexed by the low nibble of +$0F. | `02:BC69`, `02:BC80`, `02:BC8E`, `02:BCA8`, `08:D86D` |
| Morgun slot | +$0F | 1 | Low nibble selects the packed mapping. Indices $00..$0D occupy the fourteen bytes preceding $C805. Marker $0D reaches the projectile displacement region. | `02:BC64`, `02:BC89`, `02:BC8E`, `02:BBBA` |
| Contact descriptor | +$02 | 1 | Horizontal radius in pixels. Equality at the combined radius passes the native test. | `08:D8A5`, `08:D8A9`, `08:D902`, `08:D911` |
| Contact descriptor | +$03 | 1 | Vertical radius. With marker $0D, the record at $06:C891 gives (+11,0) and (15,0). At equal integer origins with both mirror bits clear the distances (7,0) fit (34,12). HasFlameContact returns false for zero height. | `08:D8B0`, `08:D8B4`, `08:D949`, `02:BCA5` |
| Enemy slot | +$16 | 1 | Animation group $39 shared by the two pipe IDs. Morgun has group $34. | `00:DA32`, `08:C697` |
| Enemy slot | +$13 | 1 | Remaining updates of the current record. Five three-update records lead to the closing bit at age 15. In group $34 script 11, eight one-update records lead to marker $0D at age 8 if this script continues. | `08:C6C7`, `08:C677`, `02:CC05`, `02:BAAF` |
| Enemy slot | +$14 | 2 | Current script offset in bank $2F. Group $34 selector 11 uses the relative word at $2F:E23B from group base $E225. It resolves to $E334. | `08:C6A9`, `08:C6BD`, `08:C6BF`, `08:C6C1`, `08:C681` |
| Morgun projectile slot | +$0A | 1 | Projectile ID $0E on successful allocation in the separate $1318 pool. | `00:DB1E`, `02:BB92` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FBCC` | `F9 FC` | `00` | `00:FCF9` | `00:D225` | ID $1F at word-table offset $3E. |
| `00:FBEE` | `4A FD` | `00` | `00:FD4A` | `00:D225` | ID $30 at offset $60. |
| `00:FC62` | `63 FE` | `00` | `00:FE63` | `00:D225` | ID $6A at offset $D4. |
| `02:CB34` | `3A CB` | `02` | `02:CB3A` | `02:CB31` | Timed setup. |
| `02:CB36` | `51 CB` | `02` | `02:CB51` | `02:CB31` | Timed update. |
| `02:CB38` | `19 CC` | `02` | `02:CC19` | `02:CB31` | Timed release. |
| `02:CB61` | `65 CB` | `02` | `02:CB65` | `02:CB59` | Nonburning branch. |
| `02:CB63` | `BD CB` | `02` | `02:CBBD` | `02:CB59` | Queued or active fire. |
| `02:CB6A` | `6E CB` | `02` | `02:CB6E` | `02:CB67` | Wait. |
| `02:CB6C` | `81 CB` | `02` | `02:CB81` | `02:CB67` | Emit and probe. |
| `02:CBC6` | `CC CB` | `02` | `02:CBCC` | `02:CBBF` | Fire setup. |
| `02:CBC8` | `E5 CB` | `02` | `02:CBE5` | `02:CBBF` | Burn countdown. |
| `02:CBCA` | `FF CB` | `02` | `02:CBFF` | `02:CBBF` | Script-controlled close. |
| `02:CC22` | `28 CC` | `02` | `02:CC28` | `02:CC1F` | Continuous setup. |
| `02:CC24` | `3E CC` | `02` | `02:CC3E` | `02:CC1F` | Continuous active. |
| `02:CC26` | `19 CC` | `02` | `02:CC19` | `02:CC1F` | Same release as $30. |
| `02:B94C` | `77 B9` | `02` | `02:B977` | `02:B947` | Morgun active. |
| `02:B9C0` | `6A BA` | `02` | `02:BA6A` | `02:B98B` | Action offset 4. |
| `02:BA71` | `A5 BA` | `02` | `02:BAA5` | `02:BA6C` | Action substate 2. |
| `02:CB44` | `D8 CD` | `06` | `06:CDD8` | `02:CB43` | Initial gas geometry in the ordinary data bank. |
| `02:CBD9` | `DD CD` | `06` | `06:CDDD` | `02:CBD8` | Fire geometry on queued entry. |
| `02:CC0A` | `D8 CD` | `06` | `06:CDD8` | `02:CC09` | Restore gas geometry. |
| `02:CC32` | `DD CD` | `06` | `06:CDDD` | `02:CC31` | Continuous fire geometry. |
| `02:BC8F` | `F7 C7` | `06` | `06:C7F7` | `02:BC8E` | Packed selector table in bank $06. |
| `02:BC7E` | `05 C8` | `06` | `06:C805` | `02:BC7D` | Body base for ten-byte stride. |
| `02:BCA6` | `4B C8` | `06` | `06:C84B` | `02:BCA5` | Flame base for five-byte stride. |
| `02:BBBB` | `91 C8` | `06` | `06:C891` | `02:BBBA` | Indexed projectile X word base, also reached from flame selector 14. |
| `00:FCFA` | `45 B9 02` | encoded | `02:B945` | `00:FCF9` | Morgun lifetime. |
| `00:FD4B` | `2F CB 02` | encoded | `02:CB2F` | `00:FD4A` | Gas lifetime. |
| `00:FE64` | `1D CC 02` | encoded | `02:CC1D` | `00:FE63` | Continuous fire lifetime. |
| `02:CB86` | `D5 D7 08` | encoded | `08:D7D5` | `02:CB85` | First overlap. |
| `08:D802` | `65 D8 08` | encoded | `08:D865` | `08:D801` | Geometry before ID. |
| `02:CBFB` | `52 D7 08` | encoded | `08:D752` | `02:CBFA` | Fire contact. |
| `02:CBC3` | `59 D8 00` | encoded | `00:D859` | `02:CBC2` | Presentation after fire action. |
| `02:CC1A` | `4B DB 00` | encoded | `00:DB4B` | `02:CC19` | Release event and slot. |
| `2F:A09C` | `25 E2 2F` | encoded | `2F:E225` | `08:C6A5` | Three-byte group $34 directory entry. Its final byte supplies DBR at $08:C6AD. |
| `2F:A0AB` | `41 E4 2F` | encoded | `2F:E441` | `08:C6A5` | Three-byte group $39 directory entry shared by $30 and $6A. |
| `02:BB88` | `1C DB 00` | encoded | `00:DB1C` | `02:BB87` | Projectile pool allocator. |
| `02:BA6F` | `77 BA` | `02` | `02:BA77` | `02:BA6C` | Action offset 0 sets up the 30-update wait. |
| `02:B987` | `62 BC` | `02` | `02:BC62` | `02:B986` | Install the temporary body. |
| `02:B99F` | `85 BC` | `02` | `02:BC85` | `02:B99E` | Publish the outgoing flame. |
| `02:CC59` | `22 DA 00` | encoded | `00:DA22` | `02:CC58` | Common slot initializer. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D1C1

Ordinary enemy slot traversal.

```asm
; Source    M   X   Instruction       Interpretation
00:D1C1   8   8   REP #$20
00:D1C3  16   8   LDA #$0D18        ; D starts at $0D18. The normal loop runs in ascending order.
00:D1C6  16   8   TCD
00:D1C7  16   8   SEP #$30          ; SEP #$30 establishes byte accumulator and indexes before the per-slot call.
00:D1C9   8   8   LDA $00
00:D1CB   8   8   BEQ $00:D1D0
00:D1CD   8   8   JSR $D211         ; Only occupied slots enter the controller path.
00:D1D0   8   8   LDA $1F27
00:D1D3   8   8   BNE $00:D1FE      ; A nonzero $1F27 diverts this path.
00:D1D5   8   8   REP #$21
00:D1D7  16   8   TDC
00:D1D8  16   8   ADC #$0040        ; Advance one $40-byte slot until the exclusive bound $10D8.
00:D1DB  16   8   CMP #$10D8
00:D1DE  16   8   BCC $00:D1C6
00:D1E0  16   8   SEP #$30
00:D1E2   8   8   RTS
```

### 00:D211

Per-actor preparation and bank-$00 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05
00:D215  16   8   STA $22
00:D217  16   8   LDA $08
00:D219  16   8   STA $24
00:D21B  16   8   SEP #$20          ; After saving position words, restore byte A. The loop supplied byte X.
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear only bit 7 of the previous presentation byte.
00:D221   8   8   LDA $0A
00:D223   8   8   ASL A
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Use twice the actor ID as a byte index into $00:FB8E.
```

### 00:FCF9

Actor $1F bridge.

```asm
; Source    M   X   Instruction       Interpretation
00:FCF9   8   8   JSL $02B945       ; Run Morgun in its current slot.
00:FCFD   8   8   RTS
```

### 00:FD4A

Actor $30 bridge.

```asm
; Source    M   X   Instruction       Interpretation
00:FD4A   8   8   JSL $02CB2F       ; Enter the lifetime dispatcher before the source fingerprint.
00:FD4E   8   8   RTS
```

### 00:FE63

Actor $6A bridge.

```asm
; Source    M   X   Instruction       Interpretation
00:FE63   8   8   JSL $02CC1D       ; Reach the other pipe independently of $30.
00:FE67   8   8   RTS
```

### 02:CB2F

Timed pipe lifetime.

```asm
; Source    M   X   Instruction       Interpretation
02:CB2F   8   8   LDX $01
02:CB31   8   8   JMP ($CB34,X)     ; Three observed offsets 0, 2, 4 select setup, update and release.
```

### 02:CB3A

Initialize the timed gas pipe.

```asm
; Source    M   X   Instruction       Interpretation
02:CB3A   8   8   JSR $CC58
02:CB3D   8   8   LDA #$02
02:CB3F   8   8   STA $26           ; Write contact strength 2 once, before ignition.
02:CB41   8   8   REP #$20
02:CB43  16   8   LDA #$CDD8
02:CB46  16   8   STA $20           ; The REP/SEP pair writes a complete gas descriptor pointer.
02:CB48  16   8   SEP #$20
02:CB4A   8   8   LDA #$1E
02:CB4C   8   8   STA $34           ; First delay is 30 active updates.
02:CB4E   8   8   STZ $33           ; Select the wait and gas branch.
02:CB50   8   8   RTL
```

### 02:CB51

Retain or dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:CB51   8   8   JSL $00D813
02:CB55   8   8   BCS $02:CB5C      ; A failed range test skips timers and selects retirement.
02:CB57   8   8   LDX $33
02:CB59   8   8   JMP ($CB61,X)     ; +$33 selects gas or burning at $02:CB61.
```

### 02:CB5C

Deferred retirement.

```asm
; Source    M   X   Instruction       Interpretation
02:CB5C   8   8   LDA #$04
02:CB5E   8   8   STA $01           ; Select lifetime 4 and return before another local update.
02:CB60   8   8   RTL
```

### 02:CB65

Nonburning inner state.

```asm
; Source    M   X   Instruction       Interpretation
02:CB65   8   8   LDX $02
02:CB67   8   8   JMP ($CB6A,X)     ; +$02 selects delay or emission.
```

### 02:CB6E

End delay and establish emission.

```asm
; Source    M   X   Instruction       Interpretation
02:CB6E   8   8   DEC $34           ; Only expiry starts gas.
02:CB70   8   8   BNE $02:CB80
02:CB72   8   8   LDA #$F0
02:CB74   8   8   STA $34           ; 240 subsequent emission updates include the expiry update.
02:CB76   8   8   LDA #$00
02:CB78   8   8   JSL $08C690       ; Select animation 0. No overlap scan on this setup call.
02:CB7C   8   8   LDA #$02
02:CB7E   8   8   STA $02           ; Arm emission for next update.
02:CB80   8   8   RTL
```

### 02:CB81

Timed gas, first overlap, queued ignition and independent presentation cadence.

```asm
; Source    M   X   Instruction       Interpretation
02:CB81   8   8   DEC $34
02:CB83   8   8   BEQ $02:CBB6      ; Expiry wins before collision. At most 239 calls to the scanner occur per release.
02:CB85   8   8   JSL $08D7D5       ; Probe in slot order. A miss or first ID zero takes the Z branch.
02:CB89   8   8   BEQ $02:CBA7
02:CB8B   8   8   CMP #$1F          ; The type test occurs after the search. A wrong ID jumps straight to cadence.
02:CB8D   8   8   BNE $02:CBA7
02:CB8F   8   8   REP #$10
02:CB91   8  16   LDX $0000         ; REP #$10 permits a 16-bit slot pointer from absolute $0000.
02:CB94   8  16   LDA $003B,X       ; A stays byte-wide. Test the winning actor's published +$3B.
02:CB97   8  16   SEP #$10
02:CB99   8   8   BEQ $02:CBA7      ; SEP #$10 preserves the zero result. No retry for an unpublished flame.
02:CB9B   8   8   LDA #$5F
02:CB9D   8   8   JSL $00851E
02:CBA1   8   8   LDA #$02
02:CBA3   8   8   STA $33           ; Queue the fire branch while retaining the gas descriptor this update.
02:CBA5   8   8   STZ $02           ; Reset its inner state for next dispatch.
02:CBA7   8   8   LDA $09CC
02:CBAA   8   8   AND #$03          ; Only phase zero of the global low two bits advances and presents gas. The scan already ran.
02:CBAC   8   8   BNE $02:CBBC
02:CBAE   8   8   JSL $08C673
02:CBB2   8   8   JML $00D859       ; A queued ignition can still present gas.
```

### 02:CBB6

Normal emission expiry.

```asm
; Source    M   X   Instruction       Interpretation
02:CBB6   8   8   LDA #$78
02:CBB8   8   8   STA $34           ; Rearm for 120 updates.
02:CBBA   8   8   STZ $02           ; Return to wait without presentation.
02:CBBC   8   8   RTL
```

### 02:CBBD

Burn branch calls one inner action and then presents.

```asm
; Source    M   X   Instruction       Interpretation
02:CBBD   8   8   LDX $02
02:CBBF   8   8   JSR ($CBC6,X)     ; Indexed JSR allows the common tail after all three actions.
02:CBC2   8   8   JML $00D859       ; Even terminal closing returns here.
```

### 02:CBCC

First burning update.

```asm
; Source    M   X   Instruction       Interpretation
02:CBCC   8   8   LDA #$5A
02:CBCE   8   8   STA $34           ; Load 90 before any burn decrement.
02:CBD0   8   8   LDA #$01
02:CBD2   8   8   JSL $08C690       ; Select script 1.
02:CBD6   8   8   REP #$20
02:CBD8  16   8   LDA #$CDDD
02:CBDB  16   8   STA $20           ; Commit the word pointer to the fire descriptor.
02:CBDD  16   8   SEP #$20
02:CBDF   8   8   LDA #$02
02:CBE1   8   8   STA $02
02:CBE3   8   8   BRA $02:CBFA      ; Enter player contact immediately without advancing the new script.
```

### 02:CBE5

Burn loop and common fire contact.

```asm
; Source    M   X   Instruction       Interpretation
02:CBE5   8   8   JSL $08C673
02:CBE9   8   8   JSR $CC75         ; Consume pulse events after advancing.
02:CBEC   8   8   DEC $34           ; Count only regular burn updates.
02:CBEE   8   8   BNE $02:CBFA
02:CBF0   8   8   LDA #$02
02:CBF2   8   8   JSL $08C690       ; At zero start closing script 2.
02:CBF6   8   8   LDA #$04
02:CBF8   8   8   STA $02
02:CBFA   8   8   JSL $08D752       ; Check player contact even on the update that selected closing.
02:CBFE   8   8   RTS
```

### 02:CBFF

Close until the terminal flag.

```asm
; Source    M   X   Instruction       Interpretation
02:CBFF   8   8   JSL $08C673
02:CC03   8   8   LDA $0F
02:CC05   8   8   BPL $02:CBFA      ; Nonterminal updates share the fire contact call.
02:CC07   8   8   REP #$20
02:CC09  16   8   LDA #$CDD8
02:CC0C  16   8   STA $20           ; On bit 7 restore the gas descriptor without calling player contact.
02:CC0E  16   8   SEP #$20
02:CC10   8   8   STZ $33           ; Return to the gas branch.
02:CC12   8   8   LDA #$78
02:CC14   8   8   STA $34           ; Use the same 120-update rearm as natural expiry.
02:CC16   8   8   STZ $02
02:CC18   8   8   RTS               ; Return through $02:CBC2. C# explicitly hides the actor here.
```

### 02:CC19

Shared release.

```asm
; Source    M   X   Instruction       Interpretation
02:CC19   8   8   JML $00DB4B       ; Both pipe IDs leave through the common slot cleanup.
```

### 02:CC1D

Independent $6A lifetime.

```asm
; Source    M   X   Instruction       Interpretation
02:CC1D   8   8   LDX $01
02:CC1F   8   8   JMP ($CC22,X)     ; The nearby routines in the fingerprint belong to this second dispatch.
```

### 02:CC28

Initialize $6A directly in fire.

```asm
; Source    M   X   Instruction       Interpretation
02:CC28   8   8   JSR $CC58
02:CC2B   8   8   LDA #$04
02:CC2D   8   8   STA $26           ; Strength 4 differs from the timed pipe's 2.
02:CC2F   8   8   REP #$20
02:CC31  16   8   LDA #$CDDD
02:CC34  16   8   STA $20           ; Install fire immediately.
02:CC36  16   8   SEP #$20
02:CC38   8   8   LDA #$01
02:CC3A   8   8   JML $08C690       ; Start animation 1 and return via the animation service.
```

### 02:CC3E

Continuous fire while retained.

```asm
; Source    M   X   Instruction       Interpretation
02:CC3E   8   8   JSL $00D813
02:CC42   8   8   BCS $02:CC53      ; Range failure exits to retirement.
02:CC44   8   8   JSL $08C673
02:CC48   8   8   JSR $CC75         ; Advance and consume the same pulse events as burning $30.
02:CC4B   8   8   JSL $08D752       ; Contact and presentation proceed without a gas scan or 90-update limit.
02:CC4F   8   8   JML $00D859
```

### 02:CC53

Defer $6A release.

```asm
; Source    M   X   Instruction       Interpretation
02:CC53   8   8   LDA #$04
02:CC55   8   8   STA $01           ; Same lifetime value 4 as $30.
02:CC57   8   8   RTL
```

### 02:CC58

Shared pipe initialization.

```asm
; Source    M   X   Instruction       Interpretation
02:CC58   8   8   JSL $00DA22
02:CC5C   8   8   LDA $11
02:CC5E   8   8   AND #$BF
02:CC60   8   8   ORA $0B           ; Clear bit 6 of the existing flags, then merge the subtype byte.
02:CC62   8   8   STA $11
02:CC64   8   8   LDA #$01
02:CC66   8   8   STA $27           ; Set the scanner's low-seven-bit eligibility value to 1.
02:CC68   8   8   LDA #$02
02:CC6A   8   8   STA $12
02:CC6C   8   8   STZ $2F
02:CC6E   8   8   LDA #$02
02:CC70   8   8   STA $01           ; Enter lifetime 2.
02:CC72   8   8   STZ $02           ; Start inner state at zero.
02:CC74   8   8   RTS
```

### 02:CC75

Event acknowledgement shared by both fire paths.

```asm
; Source    M   X   Instruction       Interpretation
02:CC75   8   8   LDA $0F
02:CC77   8   8   AND #$7F          ; Test the low seven bits independently of the end flag.
02:CC79   8   8   BEQ $02:CC83
02:CC7B   8   8   LDA #$38
02:CC7D   8   8   JSL $00851E
02:CC81   8   8   STZ $0F           ; A consumed event clears the whole byte. A lone end bit survives.
02:CC83   8   8   RTS
```

### 08:D7D5

First overlapping enemy wins.

```asm
; Source    M   X   Instruction       Interpretation
08:D7D5   8   8   REP #$10          ; Widen X and Y only. The caller's accumulator remains byte-wide.
08:D7D7   8  16   LDA $27
08:D7D9   8  16   AND #$7F
08:D7DB   8  16   STA $27           ; Strip bit 7 and write the result back. Zero, +$30 nonzero or +$0E zero goes to the miss exit.
08:D7DD   8  16   BEQ $08:D81C
08:D7DF   8  16   LDA $30
08:D7E1   8  16   BNE $08:D81C
08:D7E3   8  16   LDA $0E
08:D7E5   8  16   BEQ $08:D81C
08:D7E7   8  16   LDX #$0D18        ; Begin at $0D18 including slots earlier than the caller.
08:D7EA   8  16   REP #$20
08:D7EC  16  16   TDC
08:D7ED  16  16   STA $0000         ; Refresh the caller address before the test. Geometry also uses scratch $0000.
08:D7F0  16  16   SEP #$20
08:D7F2   8  16   CPX $0000
08:D7F5   8  16   BEQ $08:D810      ; Reject self before examining occupancy.
08:D7F7   8  16   LDA $0000,X
08:D7FA   8  16   BEQ $08:D810
08:D7FC   8  16   LDA $0030,X       ; Other occupied slots need +$30 zero. No type, presentation or health filter here.
08:D7FF   8  16   BNE $08:D810
08:D801   8  16   JSL $08D865       ; Geometry sets carry for overlap. Failure resumes scanning.
08:D805   8  16   BCC $08:D810
08:D807   8  16   LDA $000A,X       ; Load the first overlapping ID. Even ID zero ends the search.
08:D80A   8  16   STX $0000         ; Publish its slot address with X still wide.
08:D80D   8  16   SEP #$10          ; Narrow X without disturbing the ID's zero flag.
08:D80F   8   8   RTL
```

### 08:D810

Advance to the next candidate.

```asm
; Source    M   X   Instruction       Interpretation
08:D810   8  16   REP #$21          ; REP #$21 ensures word arithmetic and clears carry.
08:D812  16  16   TXA
08:D813  16  16   ADC #$0040
08:D816  16  16   TAX
08:D817  16  16   CMP #$10D8        ; Fifteen $40-byte slots through $1098 inclusive.
08:D81A  16  16   BCC $08:D7EA      ; Only misses take another pass.
```

### 08:D81C

Exhaustion and early miss.

```asm
; Source    M   X   Instruction       Interpretation
08:D81C  16  16   SEP #$32          ; Force Z set and both widths to 8. Early misses also reach this opcode with byte A.
08:D81E   8   8   RTL
```

### 08:D865

Caller descriptor gate.

```asm
; Source    M   X   Instruction       Interpretation
08:D865   8  16   PHY
08:D866   8  16   LDY $20           ; Read the gas pointer as a word. A null pointer returns carry clear.
08:D868   8  16   BNE $08:D86D
08:D86A   8  16   PLY
08:D86B   8  16   CLC
08:D86C   8  16   RTL
```

### 08:D86D

Candidate descriptor gate.

```asm
; Source    M   X   Instruction       Interpretation
08:D86D   8  16   LDY $0020,X       ; Require a nonzero pointer. A component of its geometry may be zero.
08:D870   8  16   BNE $08:D875
08:D872   8  16   PLY
08:D873   8  16   CLC
08:D874   8  16   RTL
```

### 08:D875

Collect integer centers, flags and pointers.

```asm
; Source    M   X   Instruction       Interpretation
08:D875   8  16   REP #$20
08:D877  16  16   PHX
08:D878  16  16   LDA $0005,X       ; Read the other actor's integer coordinates.
08:D87B  16  16   STA $0004
08:D87E  16  16   LDA $0008,X
08:D881  16  16   STA $0006
08:D884  16  16   LDA $05           ; Read the caller's integer coordinates.
08:D886  16  16   STA $000C
08:D889  16  16   LDA $08
08:D88B  16  16   STA $000E
08:D88E  16  16   SEP #$20
08:D890   8  16   LDA $0011,X
08:D893   8  16   STA $0008
08:D896   8  16   LDA $11
08:D898   8  16   STA $0009
08:D89B   8  16   LDY $0020,X       ; Y is the candidate descriptor and X becomes the pipe descriptor.
08:D89E   8  16   LDX $20
08:D8A0   8  16   PHD
08:D8A1   8  16   PEA $0000
08:D8A4   8  16   PLD               ; Use direct page zero for scratch.
```

### 08:D8A5

Add individual radii.

```asm
; Source    M   X   Instruction       Interpretation
08:D8A5   8  16   LDA $0002,X
08:D8A8   8  16   CLC
08:D8A9   8  16   ADC $0002,Y       ; Sum both X radii in a byte, then zero-extend.
08:D8AC   8  16   STA $00
08:D8AE   8  16   STZ $01
08:D8B0   8  16   LDA $0003,X
08:D8B3   8  16   CLC
08:D8B4   8  16   ADC $0003,Y       ; Sum Y radii, allowing a zero component in either input.
08:D8B7   8  16   STA $02
08:D8B9   8  16   STZ $03
```

### 08:D8BB

Sign and orientation of the other actor's center offset.

```asm
; Source    M   X   Instruction       Interpretation
08:D8BB   8  16   REP #$21
08:D8BD  16  16   LDA $0000,Y
08:D8C0  16  16   AND #$00FF
08:D8C3  16  16   BIT #$0080
08:D8C6  16  16   BEQ $08:D8CB
08:D8C8  16  16   ORA #$FF00        ; Extend a negative horizontal byte to a word.
08:D8CB  16  16   BIT $07           ; Word BIT tests the other actor's flag bit 6 through the high scratch byte.
08:D8CD  16  16   BVC $08:D8D3
08:D8CF  16  16   EOR #$FFFF
08:D8D2  16  16   INC A
08:D8D3  16  16   STA $0A           ; Store the resulting signed displacement.
08:D8D5  16  16   STZ $10
```

### 08:D8FF

Horizontal boundary.

```asm
; Source    M   X   Instruction       Interpretation
08:D8FF  16  16   LDA $00
08:D901  16  16   SEC
08:D902  16  16   SBC $04           ; Subtract absolute X center distance from summed radii.
08:D904  16  16   INC A
08:D905  16  16   STA $04
08:D907  16  16   BIT $0F
08:D909  16  16   BMI $08:D90F
08:D90B  16  16   EOR #$FFFF
08:D90E  16  16   INC A
08:D90F  16  16   STA $00
08:D911  16  16   BCC $08:D958      ; Equality keeps carry set and proceeds to Y.
```

### 08:D946

Vertical boundary and carry return.

```asm
; Source    M   X   Instruction       Interpretation
08:D946  16  16   LDA $02
08:D948  16  16   SEC
08:D949  16  16   SBC $06           ; Y equality likewise counts as contact.
08:D94B  16  16   INC A
08:D94C  16  16   STA $06
08:D94E  16  16   BIT $0F
08:D950  16  16   BMI $08:D956
08:D952  16  16   EOR #$FFFF
08:D955  16  16   INC A
08:D956  16  16   STA $02
08:D958  16  16   SEP #$20          ; Preserve carry, restore byte A and pop saved registers.
08:D95A   8  16   PLD
08:D95B   8  16   PLX
08:D95C   8  16   PLY
08:D95D   8  16   RTL
```

### 02:B945

Morgun lifetime entry.

```asm
; Source    M   X   Instruction       Interpretation
02:B945   8   8   LDX $01
02:B947   8   8   JMP ($B94A,X)     ; The ordinary active handler uses offset 2.
```

### 02:B977

Morgun changes descriptors around its own action.

```asm
; Source    M   X   Instruction       Interpretation
02:B977   8   8   JSL $00D813
02:B97B   8   8   BCS $02:B9A9
02:B97D   8   8   JSR $BCAD
02:B980   8   8   BCS $02:B9A5
02:B982   8   8   LDA $33
02:B984   8   8   TSB $11
02:B986   8   8   JSR $BC62         ; Install body before dispatch on the normal path.
02:B989   8   8   LDX $02
02:B98B   8   8   JSR ($B9BC,X)     ; Run the current action between the two descriptor choices.
02:B98E   8   8   JSL $08D752
02:B992   8   8   JSL $08D79A
02:B996   8   8   BEQ $02:B99E
02:B998   8   8   BMI $02:B9AD      ; A negative result bypasses the final publication.
02:B99A   8   8   LDA #$0E
02:B99C   8   8   TRB $11
02:B99E   8   8   JSR $BC85         ; The normal survivor path leaves flame geometry available to other slots.
02:B9A1   8   8   JML $00D859
```

### 02:BC62

Body publication.

```asm
; Source    M   X   Instruction       Interpretation
02:BC62   8   8   STZ $3B           ; Clear the eligibility byte before installing the body.
02:BC64   8   8   LDA $0F
02:BC66   8   8   AND #$0F
02:BC68   8   8   TAX
02:BC69   8   8   LDA $C7F7,X       ; Flags low nibble indexes a packed selector byte.
02:BC6C   8   8   AND #$0F
02:BC6E   8   8   STA $0000
02:BC71   8   8   ASL A
02:BC72   8   8   ASL A
02:BC73   8   8   CLC
02:BC74   8   8   ADC $0000
02:BC77   8   8   ASL A
02:BC78   8   8   REP #$21
02:BC7A  16   8   AND #$00FF
02:BC7D  16   8   ADC #$C805        ; Body offset is ten times the selector's low nibble from $C805.
02:BC80  16   8   STA $20           ; Write the word pointer used during the actor's own action.
02:BC82  16   8   SEP #$20
02:BC84   8   8   RTS
```

### 02:BC85

Flame publication.

```asm
; Source    M   X   Instruction       Interpretation
02:BC85   8   8   LDA #$01
02:BC87   8   8   STA $3B           ; Publish 1 to the exact byte read at $02:CB94.
02:BC89   8   8   LDA $0F
02:BC8B   8   8   AND #$0F
02:BC8D   8   8   TAX
02:BC8E   8   8   LDA $C7F7,X       ; Use the updated flags to look up the packed byte.
02:BC91   8   8   AND #$F0          ; Extract its upper nibble. Four shifts place it in bits 0 through 3.
02:BC93   8   8   LSR A
02:BC94   8   8   LSR A
02:BC95   8   8   LSR A
02:BC96   8   8   LSR A
02:BC97   8   8   STA $0000
02:BC9A   8   8   ASL A
02:BC9B   8   8   ASL A
02:BC9C   8   8   CLC
02:BC9D   8   8   ADC $0000         ; Multiply the selector by five.
02:BCA0   8   8   REP #$21
02:BCA2  16   8   AND #$00FF
02:BCA5  16   8   ADC #$C84B        ; For marker $0D, $06:C804 holds $E4. The effective address is $C84B + 14 * 5 = $C891.
02:BCA8  16   8   STA $20           ; Install that address in the same slot. The gas probe reads it before checking the publication byte.
02:BCAA  16   8   SEP #$20
02:BCAC   8   8   RTS
```

### 02:BA6A

Morgun action subdispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:BA6A   8   8   LDX $03
02:BA6C   8   8   JMP ($BA6F,X)     ; Offset 2 reaches the transition into script 11.
```

### 02:BAA5

Route to the $0D marker.

```asm
; Source    M   X   Instruction       Interpretation
02:BAA5   8   8   JSL $08C673
02:BAA9   8   8   DEC $37           ; Wait for this action timer to expire.
02:BAAB   8   8   BNE $02:BAB7
02:BAAD   8   8   LDA #$0B
02:BAAF   8   8   JSL $08C690       ; Select script $0B. Group $34 at $2F:E334 reaches low nibble $0D at age 8 and loops from the relative word at $E361 to $E34C while uninterrupted.
02:BAB3   8   8   LDA #$04
02:BAB5   8   8   STA $03           ; Advance the substate to 4.
02:BAB7   8   8   RTS
```

### 02:BBB6

Morgun projectile origin uses the same address as marker $0D.

```asm
; Source    M   X   Instruction       Interpretation
02:BBB6   8  16   REP #$20
02:BBB8  16  16   LDY $39           ; A word index selects muzzle displacements.
02:BBBA  16  16   LDA $C891,Y       ; Read a word at $C891 plus the current index. The gas probe instead interprets this region as geometry.
02:BBBD  16  16   BCS $02:BBC3
02:BBBF  16  16   EOR #$FFFF
02:BBC2  16  16   INC A
02:BBC3  16  16   CLC
02:BBC4  16  16   ADC $05
02:BBC6  16  16   STA $0005,X       ; Position the newly allocated child relative to the parent.
02:BBC9  16  16   LDA $C895,Y       ; The corresponding Y table starts four bytes later.
02:BBCC  16  16   CLC
02:BBCD  16  16   ADC $08
02:BBCF  16  16   STA $0008,X
02:BBD2  16  16   SEP #$30          ; Restore both byte widths.
02:BBD4   8   8   INC $39
02:BBD6   8   8   INC $39
02:BBD8   8   8   RTS
```

### 00:DA44

Generic initialization before pipe setup.

```asm
; Source    M   X   Instruction       Interpretation
00:DA44   8   8   STZ $30           ; Clear the scan exclusion byte.
00:DA46   8   8   REP #$20
00:DA48  16   8   STZ $1A           ; Reset the first of three motion words.
00:DA4A  16   8   STZ $1C
00:DA4C  16   8   STZ $1E
00:DA4E  16   8   SEP #$20
00:DA50   8   8   RTL
```

### 00:D813

Camera retention check.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040
00:D81F  16   8   CMP #$0180        ; Word subtraction and a bias of 64 accept camera-relative X in [-64, 320).
00:D822  16   8   BCS $00:D831
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; Y must also be in [-64, 288). Carry set retires the actor.
00:D831  16   8   SEP #$20
00:D833   8   8   RTL
```

### 00:D859

Narrower presentation check.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140        ; Accept camera-relative X in [-32, 288).
00:D868  16   8   BCS $00:D879
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100        ; Y must be in [-16, 240).
00:D877  16   8   BCC $00:D87E
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; An outside result clears the byte used by the next gas scan.
00:D87D   8   8   RTL
```

### 00:D87E

Inside presentation bounds.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Write $81. A subsequent $00:D21F leaves 1, so scans can run between quarter-rate presentations.
```

### 08:D752

Burn contact entry.

```asm
; Source    M   X   Instruction       Interpretation
08:D752   8   8   REP #$10
08:D754   8  16   LDA $27
08:D756   8  16   BEQ $08:D7D0
08:D758   8  16   LDA $0E           ; Previous presentation state also gates this path.
08:D75A   8  16   BEQ $08:D795
08:D75C   8  16   LDA $1F1D
08:D75F   8  16   BNE $08:D795
08:D761   8  16   LDA $0A62
08:D764   8  16   BNE $08:D777
08:D766   8  16   LDA $0A60
08:D769   8  16   BNE $08:D777
08:D76B   8  16   LDX #$09D8        ; The ordinary branch selects the player slot at $09D8.
08:D76E   8  16   JSL $08D865       ; Use the same geometry helper with fire active. Calling the service alone cannot establish damage.
08:D772   8  16   BCC $08:D795
08:D774   8  16   JMP $D963
```

### 00:DB4B

Release an event-linked slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20
00:DB4D   8   8   REP #$10
00:DB4F   8  16   LDX $0C           ; Test the source-event link before switching data bank.
00:DB51   8  16   BEQ $00:DB5C
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB
00:DB58   8  16   STZ $0000,X       ; A nonzero link clears the bank-$7E event status byte.
00:DB5B   8  16   PLB
00:DB5C   8  16   REP #$20
00:DB5E  16  16   STZ $00           ; Clear three words at +$00, +$02 and +$0E to retire the slot.
00:DB60  16  16   STZ $02
00:DB62  16  16   STZ $0E
00:DB64  16  16   SEP #$20
00:DB66   8  16   RTL
```

### 00:DB1C

Separate projectile allocation.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30
00:DB1E  16  16   LDX #$1318        ; Scan $1318 through $14D8 in $40-byte steps, outside the pipe's candidate pool.
00:DB21  16  16   LDA $0000,X
00:DB24  16  16   BEQ $00:DAFF      ; A free slot branches to the allocator's success path.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518
00:DB2F  16  16   BCC $00:DB21
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01
00:DB35   8  16   RTL
```

### 02:BB7D

Separate flame projectile.

```asm
; Source    M   X   Instruction       Interpretation
02:BB7D   8   8   BIT #$01
02:BB7F   8   8   BEQ $02:BBD8
02:BB81   8   8   LDA #$39
02:BB83   8   8   JSL $00851E
02:BB87   8   8   JSL $00DB1C       ; Attempt allocation only when bit 0 is set. The allocator returns X wide.
```

### 00:DAFF

Free projectile slot return.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z and restore byte A, leaving the slot index wide.
00:DB01   8  16   RTL
```

### 00:DA22

Common group selection.

```asm
; Source    M   X   Instruction       Interpretation
00:DA22   8   8   LDA #$02
00:DA24   8   8   STA $01
00:DA26   8   8   LDA #$03
00:DA28   8   8   STA $28
00:DA2A   8   8   LDA $0A
00:DA2C   8   8   DEC A             ; Double the decremented ID in byte mode.
00:DA2D   8   8   ASL A
00:DA2E   8   8   TAX
00:DA2F   8   8   LDA $A34D,X       ; At $06:A34D + 2*(ID-1), $1F gives $34. Both $30 and $6A give $39.
00:DA32   8   8   STA $16           ; Store the group used by the script resolver.
```

### 08:C690

Resolve group bank, base and relative script offset.

```asm
; Source    M   X   Instruction       Interpretation
08:C690   8   8   PHP
08:C691   8   8   PHB
08:C692   8   8   REP #$30
08:C694  16  16   STA $000E
08:C697  16  16   LDA $16           ; Use the slot group, multiplied by three.
08:C699  16  16   AND #$00FF
08:C69C  16  16   STA $000C
08:C69F  16  16   ASL A
08:C6A0  16  16   CLC
08:C6A1  16  16   ADC $000C
08:C6A4  16  16   TAX
08:C6A5  16  16   LDA $2FA000,X     ; Read the directory word. Its bank byte is read separately.
08:C6A9  16  16   STA $14
08:C6AB  16  16   SEP #$20
08:C6AD   8  16   LDA $2FA002,X
08:C6B1   8  16   PHA
08:C6B2   8  16   PLB               ; Select the script bank.
08:C6B3   8  16   REP #$20
08:C6B5  16  16   LDA $000E
08:C6B8  16  16   AND #$00FF
08:C6BB  16  16   ASL A
08:C6BC  16  16   TAY
08:C6BD  16  16   LDA ($14),Y       ; Use twice the script number as the offset to a relative word.
08:C6BF  16  16   ADC $14           ; Add the group base. Group $39 scripts 0, 1 and 2 start at $2F:E447, $E45B and $E475 respectively.
08:C6C1  16  16   STA $14
08:C6C3  16  16   SEP #$30
08:C6C5   8   8   LDA ($14)
08:C6C7   8   8   STA $13
08:C6C9   8   8   LDY #$01
08:C6CB   8   8   LDA ($14),Y
08:C6CD   8   8   STA $0F           ; Publish flags from byte 1 of the current record.
```

### 08:C673

Advance the pipe and Morgun script counters.

```asm
; Source    M   X   Instruction       Interpretation
08:C673   8   8   PHP
08:C674   8   8   PHB
08:C675   8   8   SEP #$30
08:C677   8   8   DEC $13           ; Only zero selects a new record.
08:C679   8   8   BNE $08:C6D8
08:C67B   8   8   LDA #$2F
08:C67D   8   8   PHA
08:C67E   8   8   PLB
08:C67F   8   8   REP #$21
08:C681  16   8   LDA $14
08:C683  16   8   ADC #$0003        ; Each step is three bytes.
08:C686  16   8   LDY $0F
08:C688  16   8   BPL $08:C6C1      ; A nonterminal step continues linearly. Script 2 has five three-update records before bit 7 first appears on advance 15.
08:C68A  16   8   STA $14
08:C68C  16   8   ADC ($14)         ; After a terminal step a relative word redirects the script. $2F:E473 takes fire back to $E45B. Its single event at age 6 recurs every 16 advances, giving 6, 22, 38, 54, 70 and 86 within an uninterrupted 90-update burn.
08:C68E  16   8   BRA $08:C6C1
```

### 02:BA96

Prime the Morgun action timer.

```asm
; Source    M   X   Instruction       Interpretation
02:BA96   8   8   LDA #$06
02:BA98   8   8   JSL $08C690       ; Select script 6.
02:BA9C   8   8   LDA #$1E
02:BA9E   8   8   STA $37           ; Load 30 before transitioning to the wait for script 11.
02:BAA0   8   8   LDA #$02
02:BAA2   8   8   STA $03
02:BAA4   8   8   RTS
```

### 00:8036

Default data bank after startup copy.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; Restore byte widths from the preceding word copy loop.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Select $06. Descriptor and packed-map addresses here assume this ordinary data bank, independent of the program bank.
```

### 02:BB8B

Allocator result with a word slot index.

```asm
; Source    M   X   Instruction       Interpretation
02:BB8B   8  16   BNE $02:BBD2
02:BB8D   8  16   INC $0000,X
02:BB90   8  16   LDA #$0E
02:BB92   8  16   STA $000A,X       ; Success writes projectile ID $0E outside the pipe's candidate pool.
```

## Sources

- `docs/enemies/native/review/X2-GasPipe.md`
- `docs/enemies/native/direct-control-source.json`
- `docs/enemies/native/review/X2-Morgun.md`
- `XSharp.Enemies.X2/Enemies/Functional/GasPipe.cs`
- `XSharp.Enemies.X2/Enemies/Functional/Morgun.cs`
- `XSharp.Enemies.X2/Assets/Enemies/Morgun.animations.json`
- `XSharp.Enemies.X2/Assets/Enemies/GasPipe.animations.json`
- `XSharp.Tests/X2GasPipeReviewTests.cs`
- `XSharpShared/Math/Fixed/Geometry/Box.cs`
- `XSharpShared/Math/Fixed/Interval.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/04.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/10.xlevel`
- `docs/parity/native-code/x2/x2-proximity.md`

## Open questions

- Static control flow and local data only. Placement order cannot establish allocation order, simultaneous overlap, survival, animation interruption or rendered visibility.
- The C# test directly queues ignition. A controlled comparison should swap the slot order of an eligible overlapping non-$1F blocker and a published Morgun. Compare +$33 before the next descriptor change, including a non-presentation update.
- Test the equal-origin marker $0D case independently, then move to exact edge contact with a nonzero-height record. Native carry includes equality. Box.IsOverlaping defaults to left/top inclusion with right/bottom excluded. No runtime mismatch frequency is inferred.
- The $C891 overlap with projectile offsets is a consequence of the address calculation. Authorial intent, flags $0E/$0F as map indices and frame-specific damage outcomes remain unresolved.

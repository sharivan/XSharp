# X3 — Byte encounter, magnet and two carrier attacks

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. ID $47 maps to Byte through the $80:FC6A bridge. Stages $01 through $08 each have one placement with parameter zero. Their native indices in order are 89, 42, 31, 36, 91, 41, 52 and 76. Admission still depends on resource readiness, progression, a remembered stage or random roll, and the result bits. One room actor can request three variants of projectile $1F. The follow-up distinguishes the two axes. A horizontal miss schedules a new rush after 120 updates. A vertical miss with X in range returns to the same range test. The player can move into the vertical band on the very next call. The magnet attaches on lateral terrain contact, repels in three distance bands and expires on timeout or impact. The lift holds Y for 20 calls after contact. The slam ends on the first lateral hit.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Byte body | +$01 | 1 | Even byte offset in the six-entry primary table. Setup deliberately resets the mode written by the initializer. | `3C:C446`, `3C:C4E6`, `3C:C625` |
| Byte body | +$02 | 1 | Even byte offset in the setup or combat action table. While combat action zero runs, +$03 holds the next action. | `3C:C479`, `3C:C4E4`, `3C:C500`, `3C:C553`, `3C:C627` |
| Byte body | +$03 | 1 | Entry or combat substate. Selector tables use word offsets without multiplying this byte again. | `3C:C55A`, `3C:C579`, `3C:C5A0`, `3C:C5AF`, `3C:C5D6`, `3C:C5EE` |
| Byte body | +$05 | 2 | Body integer X in pixels, initialized from camera X plus 192. | `3C:C52F` |
| Byte body | +$08 | 2 | Body integer Y initialized from camera Y minus 32. Floor checks start only after passing the vertical gate. | `3C:C538`, `3C:C58E` |
| Byte body | +$27 | 1 | HP in the low seven bits, with bit 7 set on each fill increment. | `3C:C515`, `3C:C60F`, `3C:C61A` |
| Low WRAM | $1FD9 | 1 | The high nibble is the remembered Byte stage. The stage write merges bits by OR and preserves the low nibble. | `3C:C4A3`, `3C:C4CB`, `3C:C4CE` |
| Low WRAM | $1FB2 | 1 | Bit 3 gates the introduction independently of the admission stage nibble. | `3C:C5BF`, `3C:C5D1` |
| Low WRAM | $1F1F | 2 | Current boss direct-page address, stored as a little-endian word. | `3C:C54C` |
| ROM data bank $06 | $E3EC | 5 | Five-byte actor row for ID $47 at offset 70 times five. Assembly $AD, lookup index $CC, contact one, nominal HP 32 and receiver $1B. | `3C:C4D9` |
| Byte body | +$0F | 1 | Current script flags. Bit 6 is a launch marker and bit 7 signals the terminal phase. | `3C:C6FE`, `3C:C709`, `3C:C759`, `3C:C7ED`, `3C:C849` |
| Byte body | +$1A | 2 | Signed horizontal velocity expressed in 1/256 pixel per update. The high byte is $04 or $FC and the low byte is zero during the rush. | `3C:C744`, `3C:C746` |
| Byte body | +$28 | 1 | Receiver temporarily replaced with one after a nonlethal hit. The saved row is restored by the common cooldown helper. | `3C:C4DD`, `3C:C63A`, `3C:C667` |
| Byte body | +$36 | 1 | Contact latch consumed by the moving rush. The ordinary contact pass writes it after the action, and the surviving-hit branch leaves it intact. | `3C:C64F`, `3C:C657`, `3C:C76C` |
| Byte body | +$37 | 1 | Receiver cooldown in accepted body updates. Set to 60 on the surviving-hit path. | `3C:C4EA`, `3C:C63A`, `3C:C663` |
| Byte body | +$39 | 1 | Reused phase timer. Counts include 60 facing, 60 wall impact, ten turning updates and 120 after a horizontal range miss. | `3C:C724`, `3C:C791`, `3C:C7C7`, `3C:C803`, `3C:C83C`, `3C:C85F` |
| Byte body | +$3D | 1 | Context-dependent launch latch, impact-control latch or defeat branch. The lethal check replaces the earlier attack value. | `3C:C6C4`, `3C:C6C8`, `3C:C704`, `3C:C7A4`, `3C:C7C2`, `3C:C7F6`, `3C:C856` |
| Low WRAM | $1F54 | 3 | Published primary mode, combat action and substate in that order. The magnet reads this triple on its own pass. | `3C:C692`, `3C:C697`, `3C:C69C` |
| Low WRAM | $1F57 | 1 | Saved receiver ID $1B, restored after the 60-update replacement interval. | `3C:C4DF`, `3C:C63A` |
| Byte body | +$3A | 1 | Result sequence offset. Both choices run phases zero, two, four, six, eight and ten. | `3C:C872`, `3C:C877`, `3C:C8B9`, `3C:C8F2`, `3C:C923`, `3C:C93D`, `05:A9C5`, `05:A9FE` |
| Byte body | +$3B | 2 | Retreat distance from the saved baseline, increased only on odd global counts. | `05:A9B7`, `05:A9DF`, `05:A9E1`, `05:A9ED` |
| Byte body | +$1C | 2 | Repurposed as the departure Y baseline. | `05:A9BB`, `05:A9E4`, `05:A9EA` |
| Low WRAM | $1FD8 | 1 | Bit 2 records that Byte was resolved. Bit 3 additionally records destruction. | `3C:C91E`, `3C:C974` |
| Projectile $1F | +$0B | 1 | Even subtype offset. Zero is magnet, two is lift and four is slam. | `3C:C9D3`, `3C:C9B1`, `3C:C9C3` |
| Projectile $1F | +$38 | 2 | Body direct page captured on allocation. The projectile code below uses the global triple for the magnet checks. | `3C:CA1F` |
| Projectile $1F | +$01 | 1 | Even projectile mode. Two is active, four removes the slot. | `05:B333`, `05:B36A`, `05:B391`, `05:B411`, `05:B46F`, `05:B4B2`, `05:B4C7` |
| Projectile $1F | +$02 | 1 | Secondary phase. Zero flies, two is magnet attachment and four is vertical hold. | `05:B414`, `05:B42D`, `05:B475`, `05:B48D` |
| Projectile $1F | +$20 | 2 | Bounds pointer in data bank $06. $EE4B supplies the magnet record and $EE41 the larger carrier record. | `05:B37E`, `05:B382`, `05:B3AE`, `05:B3F0` |
| Projectile $1F | +$2B | 1 | Terrain contacts. The magnet and slam use mask $03. Lift adds bit 3. | `05:B425`, `05:B485`, `05:B4BF` |
| Projectile $1F | +$3A | 2 | Attached magnet lifetime of 480. Vertical carry uses only the low byte for a 20-update hold. | `05:B431`, `05:B435`, `05:B447`, `05:B491`, `05:B4AC` |
| Low WRAM | $09DD | 2 | Player X read at carrier setup and written by a traveling slam. Magnet repulsion uses only the low byte. | `05:B3B0`, `05:B3F2`, `05:B4D1`, `05:B4EC`, `05:B4F6`, `05:B50F` |
| Low WRAM | $09E0 | 2 | Player Y is copied from both carriers while moving and from the vertical carrier during its hold. | `05:B3B5`, `05:B3F7`, `05:B499`, `05:B4A4`, `05:B4D6` |
| Low WRAM | $09CC | 1 | Global counter used by departure motion and the two slower repulsion bands. | `05:A9CB`, `05:B513`, `05:B51B` |
| Low WRAM | $0A03 | 1 | Player contact byte. Either low bit suppresses the impulse. | `05:B45B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FABD` | `6A FC` | `80` | `80:FC6A` | `80:DD24` | ID $47 indexes the word at $FA2F + $8E in the directory mirror. |
| `80:FC6B` | `44 C4 3C` | encoded | `3C:C444` | `80:FC6A` | Three-byte long-call target of the ID $47 bridge. |
| `3C:C44B` | `79 C4` | `3C` | `3C:C479` | `3C:C448` | Mode zero selects setup. |
| `3C:C44D` | `36 C6` | `3C` | `3C:C636` | `3C:C448` | Mode two selects combat. |
| `3C:C44F` | `6E C8` | `3C` | `3C:C86E` | `3C:C448` | Mode four selects a conclusion. |
| `3C:C451` | `57 C4` | `3C` | `3C:C457` | `3C:C448` | Mode six handles a countdown. |
| `3C:C453` | `63 C4` | `3C` | `3C:C463` | `3C:C448` | Mode eight forces action two. |
| `3C:C455` | `69 C4` | `3C` | `3C:C469` | `3C:C448` | Mode $0A checks the special-state result. |
| `3C:C47E` | `86 C4` | `3C` | `3C:C486` | `3C:C47B` | Admission. |
| `3C:C480` | `F9 C4` | `3C` | `3C:C4F9` | `3C:C47B` | Resource delay. |
| `3C:C482` | `0F C5` | `3C` | `3C:C50F` | `3C:C47B` | Resource wait and body positioning. |
| `3C:C484` | `5A C5` | `3C` | `3C:C55A` | `3C:C47B` | Entry sequence. |
| `3C:C56B` | `77 C5` | `3C` | `3C:C577` | `3C:C55C` | Drop initialization. |
| `3C:C56D` | `82 C5` | `3C` | `3C:C582` | `3C:C55C` | Falling. |
| `3C:C56F` | `A9 C5` | `3C` | `3C:C5A9` | `3C:C55C` | Landing. |
| `3C:C571` | `B8 C5` | `3C` | `3C:C5B8` | `3C:C55C` | Introduction gate. |
| `3C:C573` | `E7 C5` | `3C` | `3C:C5E7` | `3C:C55C` | Active dialogue. |
| `3C:C575` | `07 C6` | `3C` | `3C:C607` | `3C:C55C` | HP fill. |
| `3C:C492` | `7B E2 02` | encoded | `02:E27B` | `3C:C491` | Cleared-stage byte check. |
| `3C:C498` | `FB E0 02` | encoded | `02:E0FB` | `3C:C497` | Count eight nonzero weapon pairs. |
| `3C:C4B0` | `35 BE 04` | encoded | `04:BE35` | `3C:C4AF` | Random low-bit admission. |
| `3C:C4DA` | `5C E1 02` | encoded | `02:E15C` | `3C:C4D9` | Common enemy initialization. |
| `3C:C50C` | `DC B1 00` | encoded | `00:B1DC` | `3C:C50B` | Start the object service. |
| `3C:C6CB` | `D3 C6` | `3C` | `3C:C6D3` | `3C:C640` | Action zero is the timed facing interval. |
| `3C:C6CD` | `E2 C6` | `3C` | `3C:C6E2` | `3C:C640` | Action two throws a magnet. |
| `3C:C6CF` | `2D C7` | `3C` | `3C:C72D` | `3C:C640` | Action four is the rush. |
| `3C:C6D1` | `DC C7` | `3C` | `3C:C7DC` | `3C:C640` | Action six coordinates the two carriers. |
| `3C:C6E7` | `ED C6` | `3C` | `3C:C6ED` | `3C:C6E4` | Initialize the throw. |
| `3C:C6E9` | `FA C6` | `3C` | `3C:C6FA` | `3C:C6E4` | Check the one-time marker. |
| `3C:C6EB` | `18 C7` | `3C` | `3C:C718` | `3C:C6E4` | Finish recovery. |
| `3C:C732` | `38 C7` | `3C` | `3C:C738` | `3C:C72F` | Set signed speed. |
| `3C:C734` | `55 C7` | `3C` | `3C:C755` | `3C:C72F` | Wind up, then rush. |
| `3C:C736` | `A0 C7` | `3C` | `3C:C7A0` | `3C:C72F` | Hold after wall contact. |
| `3C:C7E1` | `E9 C7` | `3C` | `3C:C7E9` | `3C:C7DE` | Attempt the lift. |
| `3C:C7E3` | `0C C8` | `3C` | `3C:C80C` | `3C:C7DE` | Turn. |
| `3C:C7E5` | `19 C8` | `3C` | `3C:C819` | `3C:C7DE` | Retest X and Y. |
| `3C:C7E7` | `45 C8` | `3C` | `3C:C845` | `3C:C7DE` | Attempt the punch. |
| `3C:C644` | `74 CB 04` | encoded | `04:CB74` | `3C:C643` | Player weapon pass. |
| `3C:C652` | `31 CB 04` | encoded | `04:CB31` | `3C:C651` | Refresh contact only on the no-hit path. |
| `3C:C820` | `99 DA 02` | encoded | `02:DA99` | `3C:C81F` | Unsigned biased horizontal range test. |
| `3C:C828` | `B8 DA 02` | encoded | `02:DAB8` | `3C:C827` | Independent vertical test. |
| `3C:C850` | `6A CD 04` | encoded | `04:CD6A` | `3C:C84F` | Player damage before horizontal carrier allocation. |
| `3C:C670` | `AB C6` | `3C` | `3C:C6AB` | `3C:C66F` | Determine the outcome before clearing the combat action. |
| `3C:C87C` | `94 C8` | `3C` | `3C:C894` | `3C:C879` | Begin the result sequence. |
| `3C:C87E` | `BD C8` | `3C` | `3C:C8BD` | `3C:C879` | Wait before dialogue $37. |
| `3C:C880` | `EB C8` | `3C` | `3C:C8EB` | `3C:C879` | Poll dialogue status. |
| `3C:C882` | `13 C9` | `3C` | `3C:C913` | `3C:C879` | Record destruction. |
| `3C:C884` | `2B C9` | `3C` | `3C:C92B` | `3C:C879` | Wait for effect completion. |
| `3C:C886` | `44 C9` | `3C` | `3C:C944` | `3C:C879` | Release the room. |
| `3C:C888` | `94 C8` | `3C` | `3C:C894` | `3C:C874` | Begin the result sequence. |
| `3C:C88A` | `D3 C8` | `3C` | `3C:C8D3` | `3C:C874` | Wait before dialogue $36. |
| `3C:C88C` | `EB C8` | `3C` | `3C:C8EB` | `3C:C874` | Poll dialogue status. |
| `3C:C88E` | `72 C9` | `3C` | `3C:C972` | `3C:C874` | Record retreat. |
| `3C:C890` | `7B C9` | `3C` | `3C:C97B` | `3C:C874` | Alternate above and below departure Y. |
| `3C:C892` | `44 C9` | `3C` | `3C:C944` | `3C:C874` | Release the room. |
| `3C:C978` | `B2 A9 05` | encoded | `05:A9B2` | `3C:C977` | Initialize departure from the current Y. |
| `3C:C97C` | `CB A9 05` | encoded | `05:A9CB` | `3C:C97B` | Advance departure using the global counter. |
| `3C:C707` | `C8 C9` | `3C` | `3C:C9C8` | `3C:C706` | Request a magnet. |
| `3C:C76A` | `7F C9` | `3C` | `3C:C97F` | `3C:C769` | Time the moving-rush effect. |
| `3C:C7F4` | `A4 C9` | `3C` | `3C:C9A4` | `3C:C7F3` | Request a vertical carrier. |
| `3C:C854` | `B6 C9` | `3C` | `3C:C9B6` | `3C:C853` | Request a horizontal carrier. |
| `3C:C9AD` | `D9 C9` | `3C` | `3C:C9D9` | `3C:C9AC` | Initialize lift. |
| `3C:C9BF` | `D9 C9` | `3C` | `3C:C9D9` | `3C:C9BE` | Initialize slam. |
| `3C:C9D1` | `D9 C9` | `3C` | `3C:C9D9` | `3C:C9D0` | Initialize magnet. |
| `3C:C9A7` | `DE D8 02` | encoded | `02:D8DE` | `3C:C9A6` | Probe the projectile pool. The callers use Z as the free-slot signal. |
| `80:F916` | `D4 F9` | `80` | `80:F9D4` | `80:DCBD` | Projectile $1F selects this bridge. |
| `80:F9D5` | `33 B3 05` | encoded | `05:B333` | `80:F9D4` | Magnet, vertical carrier and horizontal carrier share one handler. |
| `05:B338` | `5D B3` | `05` | `05:B35D` | `05:B335` | Initialize by subtype. |
| `05:B33A` | `FF B3` | `05` | `05:B3FF` | `05:B335` | Update by subtype. |
| `05:B33C` | `DC B4` | `05` | `05:B4DC` | `05:B335` | Remove the projectile. |
| `05:B33E` | `44 B3` | `05` | `05:B344` | `05:B335` | Check special status or remaining delay. |
| `05:B340` | `50 B3` | `05` | `05:B350` | `05:B335` | Force secondary phase two. |
| `05:B342` | `56 B3` | `05` | `05:B356` | `05:B335` | Transfer to the shared special-mode service. |
| `05:B362` | `68 B3` | `05` | `05:B368` | `05:B35F` | Launch a magnet. |
| `05:B364` | `8A B3` | `05` | `05:B38A` | `05:B35F` | Start vertical carry. |
| `05:B366` | `C1 B3` | `05` | `05:B3C1` | `05:B35F` | Start horizontal carry. |
| `05:B404` | `0A B4` | `05` | `05:B40A` | `05:B401` | Magnet owner check and movement. |
| `05:B406` | `75 B4` | `05` | `05:B475` | `05:B401` | Vertical carry and hold. |
| `05:B408` | `B5 B4` | `05` | `05:B4B5` | `05:B401` | Horizontal carry. |
| `05:B419` | `1D B4` | `05` | `05:B41D` | `05:B416` | Fly until lateral contact. |
| `05:B41B` | `45 B4` | `05` | `05:B445` | `05:B416` | Count down and apply repulsion. |
| `05:B41E` | `F3 D7 02` | encoded | `02:D7F3` | `05:B41D` | Advance horizontally. |
| `05:B422` | `F7 C0 04` | encoded | `04:C0F7` | `05:B421` | Resolve terrain and populate +$2B. |
| `05:B47E` | `F8 D6 02` | encoded | `02:D6F8` | `05:B47D` | Advance with vertical acceleration. |
| `05:B494` | `6A CD 04` | encoded | `04:CD6A` | `05:B493` | Apply lift impact. |
| `05:B4CA` | `6A CD 04` | encoded | `04:CD6A` | `05:B4C9` | Apply slam impact. |
| `05:B4DD` | `33 D9 02` | encoded | `02:D933` | `05:B4DC` | Release a projectile. |
| `05:B463` | `E0 B4` | `05` | `05:B4E0` | `05:B462` | Calculate the magnet impulse. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD20

Resolve the actor program-bank word.

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A           ; A and indices are bytes. The preceding SEP #$20 restored byte A after saving integer coordinates in the $40-byte enemy slot.
80:DD22   8   8   ASL A             ; Scale actor ID $47 to the byte offset $8E.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; $FA2F + $8E selects $FABD. Bank $80 is the ROM mirror used for this directory.
```

### 80:FC6A

Pass the placed actor to Byte's bank.

```asm
; Source    M   X   Instruction       Interpretation
80:FC6A   8   8   JSL $3CC444       ; The bridge selected by $80:FABD calls the bank $3C controller.
80:FC6E   8   8   RTS               ; Return to the ordinary actor pass.
```

### 3C:C444

Dispatch six body modes.

```asm
; Source    M   X   Instruction       Interpretation
3C:C444   8   8   SEP #$30          ; Select 8-bit A and indices on entry.
3C:C446   8   8   LDX $01           ; The mode byte is an even offset, already scaled by two.
3C:C448   8   8   JMP ($C44B,X)     ; Jump via the six little-endian words at $3C:C44B. No bounds check is local to this entry.
```

### 3C:C457

Process mode six.

```asm
; Source    M   X   Instruction       Interpretation
3C:C457   8   8   LDA $33
3C:C459   8   8   BMI $3C:C45F      ; A negative +$33 bypasses the countdown.
3C:C45B   8   8   DEC $30
3C:C45D   8   8   BNE $3C:C476      ; A nonzero timer after decrement rejoins combat.
3C:C45F   8   8   JML $02DB3F       ; Otherwise tail-call the shared state handler.
```

### 3C:C463

Route mode eight into the throw action.

```asm
; Source    M   X   Instruction       Interpretation
3C:C463   8   8   LDA #$02
3C:C465   8   8   STA $02           ; Set secondary action two while preserving the primary mode.
3C:C467   8   8   BRA $3C:C476      ; Continue with combat processing.
```

### 3C:C469

Check whether the shared special state ended in defeat.

```asm
; Source    M   X   Instruction       Interpretation
3C:C469   8   8   JSL $02DDFE       ; Run the shared special-state service.
3C:C46D   8   8   LDA $01
3C:C46F   8   8   CMP #$04
3C:C471   8   8   BNE $3C:C476      ; Only primary mode four redirects to the lethal path.
3C:C473   8   8   JMP $C66F         ; Enter the same last-column classification used by combat.
```

### 3C:C476

Rejoin the combat pass.

```asm
; Source    M   X   Instruction       Interpretation
3C:C476   8   8   JMP $C636         ; Resume at $3C:C636 without passing through mode dispatch again.
```

### 3C:C479

Choose one of four encounter setup phases.

```asm
; Source    M   X   Instruction       Interpretation
3C:C479   8   8   LDX $02
3C:C47B   8   8   JMP ($C47E,X)     ; Primary mode zero uses +$02 as a byte offset into $3C:C47E.
```

### 3C:C486

Wait for both scene services.

```asm
; Source    M   X   Instruction       Interpretation
3C:C486   8   8   LDA $1F5D
3C:C489   8   8   AND #$04          ; Keep bit 2 of the pending tile service byte.
3C:C48B   8   8   ORA $0040         ; Combine with the object service busy byte.
3C:C48E   8   8   BEQ $3C:C491      ; Any pending service postpones admission. No random number is consumed here.
3C:C490   8   8   RTL
```

### 3C:C491

Test cleared stage, weapon count, remembered stage and result bits in order.

```asm
; Source    M   X   Instruction       Interpretation
3C:C491   8   8   JSL $02E27B       ; $02:E27B indexes $06:BC4D with $1FAE and tests the byte at $1FBB plus that offset.
3C:C495   8   8   BCS $3C:C4BE      ; A nonzero required byte removes the actor before counting weapons.
3C:C497   8   8   JSL $02E0FB       ; $02:E0FB counts nonzero pairs starting at $1FBB, stride two, for eight entries.
3C:C49B   8   8   CMP #$07
3C:C49D   8   8   BEQ $3C:C4B7      ; Exactly seven bypasses the remembered-stage and random tests.
3C:C49F   8   8   CMP #$05
3C:C4A1   8   8   BMI $3C:C4BE      ; Counts below five reject. A count of eight would fall through if the cleared-stage gate somehow allowed it.
3C:C4A3   8   8   LDA $1FD9
3C:C4A6   8   8   LSR A
3C:C4A7   8   8   LSR A
3C:C4A8   8   8   LSR A
3C:C4A9   8   8   LSR A
3C:C4AA   8   8   CMP $1FAE         ; Compare the high nibble of $1FD9 with the current stage.
3C:C4AD   8   8   BEQ $3C:C4B7      ; Same-stage retries bypass the roll.
3C:C4AF   8   8   JSL $04BE35       ; Consume one random value before consulting the result bits.
3C:C4B3   8   8   AND #$01
3C:C4B5   8   8   BEQ $3C:C4BE      ; A clear low bit rejects.
3C:C4B7   8   8   LDA $1FD8
3C:C4BA   8   8   BIT #$0C          ; Either result bit in mask $0C blocks admission.
3C:C4BC   8   8   BEQ $3C:C4C2
3C:C4BE   8   8   JML $02D928       ; Rejected encounters go directly to the record clear at $02:D928, after the optional marker clear of $02:D917.
```

### 3C:C4C2

Remember the stage and schedule room setup.

```asm
; Source    M   X   Instruction       Interpretation
3C:C4C2   8   8   LDA $1FAE
3C:C4C5   8   8   AND #$0F          ; Shift the low stage nibble to the upper half of the byte.
3C:C4C7   8   8   ASL A
3C:C4C8   8   8   ASL A
3C:C4C9   8   8   ASL A
3C:C4CA   8   8   ASL A
3C:C4CB   8   8   ORA $1FD9         ; OR with the existing byte without clearing its prior high nibble.
3C:C4CE   8   8   STA $1FD9         ; Store the merged stage byte.
3C:C4D1   8   8   LDY #$01
3C:C4D3   8   8   LDA #$F6
3C:C4D5   8   8   JSL $00856D       ; Issue the room transition request.
3C:C4D9   8   8   JSL $02E15C       ; The common initializer reads DBR $06, offset $E28E + 5 * ($47 - 1) = $E3EC. It returns byte widths.
3C:C4DD   8   8   LDA $28
3C:C4DF   8   8   STA $1F57         ; Save receiver $1B in shared scratch for restoration after hits.
3C:C4E2   8   8   LDA #$02
3C:C4E4   8   8   STA $02           ; Advance setup to phase two.
3C:C4E6   8   8   STZ $01           ; Undo the common initializer's mode-two write so the next call stays in setup.
3C:C4E8   8   8   STZ $03
3C:C4EA   8   8   STZ $37           ; Clear the receiver cooldown.
3C:C4EC   8   8   LDA #$01
3C:C4EE   8   8   TSB $1F5F         ; Set encounter bit zero.
3C:C4F1   8   8   LDA #$1E
3C:C4F3   8   8   STA $39           ; Delay 30 calls.
3C:C4F5   8   8   JML $04D1CA       ; Transfer to the shared player lock routine.
```

### 3C:C4F9

Count the object request delay.

```asm
; Source    M   X   Instruction       Interpretation
3C:C4F9   8   8   DEC $39
3C:C4FB   8   8   BEQ $3C:C4FE      ; Only the decrement to zero starts loading.
3C:C4FD   8   8   RTL
```

### 3C:C4FE

Request the stage-specific object selector.

```asm
; Source    M   X   Instruction       Interpretation
3C:C4FE   8   8   LDA #$04
3C:C500   8   8   STA $02           ; Advance setup to phase four.
3C:C502   8   8   LDX $1FAE
3C:C505   8   8   LDA $EA66,X       ; Under DBR $06, indices one through eight all read $11 from $EA66 + stage.
3C:C508   8   8   STA $1F18         ; Write the selector before scheduling the service.
3C:C50B   8   8   JML $00B1DC       ; The object service marks $0040 busy.
```

### 3C:C50F

Wait for the object service to finish.

```asm
; Source    M   X   Instruction       Interpretation
3C:C50F   8   8   LDA $0040
3C:C512   8   8   BEQ $3C:C515      ; A zero service byte admits body initialization. Loading time is independent of the 30-tick delay.
3C:C514   8   8   RTL
```

### 3C:C515

Place Byte relative to the current camera and prepare the entry sequence.

```asm
; Source    M   X   Instruction       Interpretation
3C:C515   8   8   STZ $27           ; Clear the initial HP so entry can fill it later.
3C:C517   8   8   STZ $18
3C:C519   8   8   LDA #$06
3C:C51B   8   8   STA $12           ; Use submission group six.
3C:C51D   8   8   LDA #$29
3C:C51F   8   8   STA $11
3C:C521   8   8   STA $38           ; Cache the base flags $29 for later restoration.
3C:C523   8   8   LDA #$CC
3C:C525   8   8   STA $10
3C:C527   8   8   REP #$21          ; Widen A and clear carry.
3C:C529  16   8   LDA #$00C0
3C:C52C  16   8   ADC $1E5D
3C:C52F  16   8   STA $05           ; Integer X is camera X plus 192.
3C:C531  16   8   LDA #$FFE0
3C:C534  16   8   CLC
3C:C535  16   8   ADC $1E60
3C:C538  16   8   STA $08           ; Integer Y is camera Y minus 32.
3C:C53A  16   8   LDA #$EA5C
3C:C53D  16   8   STA $20           ; Descriptor $06:EA5C uses half extents (26,40) and (32,40), with horizontal offsets ten and four.
3C:C53F  16   8   LDA #$FD00
3C:C542  16   8   STA $1C           ; Native vertical velocity $FD00 gives three pixels downward per update.
3C:C544  16   8   STZ $1A
3C:C546  16   8   LDA #$F505
3C:C549  16   8   STA $31           ; Set the transfer descriptor offset.
3C:C54B  16   8   TDC
3C:C54C  16   8   STA $1F1F         ; Publish this direct page as the current boss slot.
3C:C54F  16   8   SEP #$20
3C:C551   8   8   LDA #$06
3C:C553   8   8   STA $02           ; Select the entry sequence.
3C:C555   8   8   LDA #$1E
3C:C557   8   8   STA $39           ; Seed a 30-tick wait which does not run during descent.
3C:C559   8   8   RTL
```

### 3C:C55A

Dispatch entry phases before presentation.

```asm
; Source    M   X   Instruction       Interpretation
3C:C55A   8   8   LDX $03
3C:C55C   8   8   JSR ($C56B,X)     ; Six words use +$03 as an even offset.
3C:C55F   8   8   JSL $02D636       ; Submit after processing the phase.
3C:C563   8   8   JSL $04B94A       ; Advance the selected script before tail-processing the body.
3C:C567   8   8   JML $04BCA2
```

### 3C:C577

Start the drop.

```asm
; Source    M   X   Instruction       Interpretation
3C:C577   8   8   LDA #$02
3C:C579   8   8   STA $03           ; Set entry substate two.
3C:C57B   8   8   LDA #$00
3C:C57D   8   8   JSL $04B967       ; Select script zero. Motion begins on the following call.
3C:C581   8   8   RTS
```

### 3C:C582

Drop until both the height gate and floor contact permit landing.

```asm
; Source    M   X   Instruction       Interpretation
3C:C582   8   8   JSL $02D812       ; Subtract the negative Y velocity from the fixed-point position.
3C:C586   8   8   REP #$21
3C:C588  16   8   LDA $1E60
3C:C58B  16   8   ADC #$0078
3C:C58E  16   8   CMP $08           ; Compare camera Y plus 120 against the new integer Y.
3C:C590  16   8   SEP #$20
3C:C592   8   8   BPL $3C:C5A8      ; BPL skips terrain resolution while the actor is at or above the threshold for ordinary room coordinates.
3C:C594   8   8   JSL $04C0F7       ; Only below the threshold request terrain contact.
3C:C598   8   8   LDA $2B
3C:C59A   8   8   BIT #$04
3C:C59C   8   8   BEQ $3C:C5A8      ; Without bit 2 in +$2B the descent continues.
3C:C59E   8   8   LDA #$04
3C:C5A0   8   8   STA $03           ; Advance to the landing animation wait.
3C:C5A2   8   8   LDA #$00
3C:C5A4   8   8   JSL $04B967       ; Initialize selector zero again.
3C:C5A8   8   8   RTS
```

### 3C:C5A9

Wait for the landing script terminal flag.

```asm
; Source    M   X   Instruction       Interpretation
3C:C5A9   8   8   LDA $0F
3C:C5AB   8   8   BPL $3C:C5A8      ; Bit 7 clear returns to the entry tail.
3C:C5AD   8   8   LDA #$06
3C:C5AF   8   8   STA $03           ; Set substate six.
3C:C5B1   8   8   LDA #$00
3C:C5B3   8   8   JSL $04B967       ; Reload script zero.
3C:C5B7   8   8   RTS
```

### 3C:C5B8

Wait before choosing the introduction.

```asm
; Source    M   X   Instruction       Interpretation
3C:C5B8   8   8   LDA $39
3C:C5BA   8   8   BEQ $3C:C5BF      ; Only a call starting at zero reads the introduction flag.
3C:C5BC   8   8   DEC $39           ; The last decrement still returns without branching to dialogue.
3C:C5BE   8   8   RTS
```

### 3C:C5BF

Read the introduction bit independently from the remembered stage.

```asm
; Source    M   X   Instruction       Interpretation
3C:C5BF   8   8   LDA $1FB2
3C:C5C2   8   8   BIT #$08
3C:C5C4   8   8   BEQ $3C:C5CF      ; If $1FB2 bit 3 is clear, start the first introduction.
3C:C5C6   8   8   LDA #$78
3C:C5C8   8   8   STA $39           ; Otherwise use a 120-tick countdown.
3C:C5CA   8   8   LDA #$0A
3C:C5CC   8   8   STA $03           ; Enter the HP fill state directly.
3C:C5CE   8   8   RTS
```

### 3C:C5CF

Record that the first introduction was requested.

```asm
; Source    M   X   Instruction       Interpretation
3C:C5CF   8   8   LDA #$08
3C:C5D1   8   8   TSB $1FB2         ; Set bit 3 in $1FB2.
3C:C5D4   8   8   LDA #$08
3C:C5D6   8   8   STA $03           ; Select the dialogue wait and set +$3B to eight.
3C:C5D8   8   8   STA $3B
3C:C5DA   8   8   LDA #$35
3C:C5DC   8   8   STA $0008         ; Pass the introduction selector in shared scratch and $1F56.
3C:C5DF   8   8   STA $1F56
3C:C5E2   8   8   JSL $02FCB1       ; Start the shared dialogue service.
3C:C5E6   8   8   RTS
```

### 3C:C5E7

Finish the introduction when the dialogue state is nonnegative.

```asm
; Source    M   X   Instruction       Interpretation
3C:C5E7   8   8   LDA $1F3F
3C:C5EA   8   8   BMI $3C:C5F5      ; Bit 7 set takes the dialogue maintenance path.
3C:C5EC   8   8   LDA #$0A
3C:C5EE   8   8   STA $03           ; Otherwise select HP fill.
3C:C5F0   8   8   LDA #$02
3C:C5F2   8   8   STA $39           ; Seed a two-tick first interval.
3C:C5F4   8   8   RTS
```

### 3C:C5F5

Maintain the live introduction.

```asm
; Source    M   X   Instruction       Interpretation
3C:C5F5   8   8   LDA #$00
3C:C5F7   8   8   STA $0000         ; Set scratch arguments zero, ten and zero.
3C:C5FA   8   8   LDA #$0A
3C:C5FC   8   8   STA $0001
3C:C5FF   8   8   STZ $0002
3C:C602   8   8   JSL $02E24B       ; Call the shared dialogue update.
3C:C606   8   8   RTS
```

### 3C:C607

Fill HP in two-update intervals.

```asm
; Source    M   X   Instruction       Interpretation
3C:C607   8   8   DEC $39
3C:C609   8   8   BNE $3C:C635      ; Only zero after decrement enters the fill step.
3C:C60B   8   8   LDA #$02
3C:C60D   8   8   STA $39           ; Reload two before checking HP.
3C:C60F   8   8   LDA $27
3C:C611   8   8   AND #$7F          ; Ignore the high status bit.
3C:C613   8   8   CMP #$20
3C:C615   8   8   BEQ $3C:C623      ; Combat starts on the next check that already sees 32.
3C:C617   8   8   INC A
3C:C618   8   8   ORA #$80
3C:C61A   8   8   STA $27           ; Store the incremented HP with bit 7 set.
3C:C61C   8   8   LDA #$15
3C:C61E   8   8   JSL $01802B       ; Signal a fill step.
3C:C622   8   8   RTS
```

### 3C:C623

Enable combat after the fill.

```asm
; Source    M   X   Instruction       Interpretation
3C:C623   8   8   LDA #$02
3C:C625   8   8   STA $01           ; Write mode two and action two, entering the throw.
3C:C627   8   8   STA $02
3C:C629   8   8   STZ $03           ; Reset the nested phase.
3C:C62B   8   8   JSL $04D1EF       ; Request player release.
3C:C62F   8   8   LDA #$1A
3C:C631   8   8   JSL $0084BC       ; Issue the encounter transition command.
3C:C635   8   8   RTS
```

### 3C:C636

Run the combat action before collision scans.

```asm
; Source    M   X   Instruction       Interpretation
3C:C636   8   8   JSL $04D8D5       ; If the low seven player HP bits are zero, $04:D8D5 sets body inhibition +$30 to one.
3C:C63A   8   8   JSL $02DF64       ; $02:DF64 handles the 60-update receiver interval and restores +$28 from $1F57 when +$37 reaches zero.
3C:C63E   8   8   LDX $02
3C:C640   8   8   JSR ($C6CB,X)     ; Use +$02 as a byte offset into four combat words.
3C:C643   8   8   JSL $04CB74       ; Scan the weapon records before checking the player.
3C:C647   8   8   BMI $3C:C66F      ; A negative result enters the lethal handler.
3C:C649   8   8   BNE $3C:C65B      ; A positive result sets the temporary receiver and bypasses the contact-latch refresh.
3C:C64B   8   8   LDA $27
3C:C64D   8   8   BEQ $3C:C66F      ; Even with a zero scan result, zero body HP requests defeat.
3C:C64F   8   8   STZ $36           ; Only this path resets the contact byte.
3C:C651   8   8   JSL $04CB31       ; Request player contact.
3C:C655   8   8   BEQ $3C:C690      ; A zero result leaves the byte cleared.
3C:C657   8   8   INC $36           ; Save contact for a later rush action. The current action already ran.
3C:C659   8   8   BRA $3C:C690
```

### 3C:C65B

Replace the damage receiver after a surviving hit.

```asm
; Source    M   X   Instruction       Interpretation
3C:C65B   8   8   LDA #$21
3C:C65D   8   8   JSL $018000       ; Signal the hit before starting the interval.
3C:C661   8   8   LDA #$3C
3C:C663   8   8   STA $37           ; Set 60 updates.
3C:C665   8   8   LDA #$01
3C:C667   8   8   STA $28           ; Temporarily use receiver one.
3C:C669   8   8   LDA #$0E
3C:C66B   8   8   TRB $11           ; Clear the three flag bits selected by $0E.
3C:C66D   8   8   BRA $3C:C690      ; Do not refresh +$36 during this branch.
```

### 3C:C66F

Classify a lethal result and stop the fight.

```asm
; Source    M   X   Instruction       Interpretation
3C:C66F   8   8   JSR $C6AB         ; Translate the last player weapon column to the outcome latch.
3C:C672   8   8   LDA #$04
3C:C674   8   8   STA $01           ; Switch to primary mode four.
3C:C676   8   8   STZ $02           ; Clear action, substate, conclusion phase and explosion state.
3C:C678   8   8   STZ $03
3C:C67A   8   8   STZ $3A
3C:C67C   8   8   STZ $34
3C:C67E   8   8   LDY #$01
3C:C680   8   8   LDA #$F6
3C:C682   8   8   JSL $00856D       ; Issue the encounter transition request.
3C:C686   8   8   LDA #$00
3C:C688   8   8   JSL $04B967       ; Select the neutral body script.
3C:C68C   8   8   JSL $04D1CA       ; Request player lock, then publish the new mode on this same update.
```

### 3C:C690

Publish body state to the independent projectile controller.

```asm
; Source    M   X   Instruction       Interpretation
3C:C690   8   8   LDA $01
3C:C692   8   8   STA $1F54         ; Publish primary mode. Four causes the magnet to retire.
3C:C695   8   8   LDA $02
3C:C697   8   8   STA $1F55         ; Publish action, including rush action four.
3C:C69A   8   8   LDA $03
3C:C69C   8   8   STA $1F56         ; Publish the nested phase. Rush phase four requests magnet removal.
3C:C69F   8   8   JSL $02D636       ; Submit the body before advancing the script.
3C:C6A3   8   8   JSL $04B94A       ; Animation flags observed by the action precede this advance.
3C:C6A7   8   8   JML $04BCA2       ; Finish through the shared presentation service.
```

### 3C:C6AB

Classify the final weapon column.

```asm
; Source    M   X   Instruction       Interpretation
3C:C6AB   8   8   LDA $1F2F         ; Read the global last attack column.
3C:C6AE   8   8   CMP #$0B
3C:C6B0   8   8   BEQ $3C:C6C8      ; Column $0B chooses destruction.
3C:C6B2   8   8   CMP #$14
3C:C6B4   8   8   BEQ $3C:C6C8      ; Column $14 also destroys.
3C:C6B6   8   8   CMP #$1C
3C:C6B8   8   8   BEQ $3C:C6C8      ; Column $1C also destroys.
3C:C6BA   8   8   CMP #$0E
3C:C6BC   8   8   BEQ $3C:C6C8      ; Column $0E also destroys.
3C:C6BE   8   8   CMP #$17
3C:C6C0   8   8   BEQ $3C:C6C8      ; Column $17 is the final destruction case.
3C:C6C2   8   8   LDA #$01
3C:C6C4   8   8   STA $3D           ; All other columns set the retreat latch.
3C:C6C6   8   8   BRA $3C:C6CA
```

### 3C:C6C8

Mark destruction.

```asm
; Source    M   X   Instruction       Interpretation
3C:C6C8   8   8   STZ $3D           ; Clear +$3D. The result bits are written later in the conclusion.
3C:C6CA   8   8   RTS
```

### 3C:C6D3

Face the player and count down to a chosen action.

```asm
; Source    M   X   Instruction       Interpretation
3C:C6D3   8   8   JSL $02E13F       ; $02:E13F tests the sign of player X minus body X and sets the right-facing bit for equality.
3C:C6D7   8   8   DEC $39
3C:C6D9   8   8   BNE $3C:C6E1      ; Wait while time remains.
3C:C6DB   8   8   LDA $03
3C:C6DD   8   8   STA $02           ; Move the pending action from +$03 into +$02.
3C:C6DF   8   8   STZ $03           ; Clear the nested phase. The new action starts on a later call.
3C:C6E1   8   8   RTS
```

### 3C:C6E2

Dispatch three throw phases.

```asm
; Source    M   X   Instruction       Interpretation
3C:C6E2   8   8   LDX $03
3C:C6E4   8   8   JMP ($C6E7,X)     ; Even offsets select preparation, attack or recovery.
```

### 3C:C6ED

Begin a magnet throw.

```asm
; Source    M   X   Instruction       Interpretation
3C:C6ED   8   8   LDA #$02
3C:C6EF   8   8   STA $03           ; Select phase two.
3C:C6F1   8   8   STZ $3D           ; Clear the one-shot latch.
3C:C6F3   8   8   LDA #$0E
3C:C6F5   8   8   JSL $04B967       ; Start selector $0E.
3C:C6F9   8   8   RTS
```

### 3C:C6FA

Consume the first throw marker.

```asm
; Source    M   X   Instruction       Interpretation
3C:C6FA   8   8   LDA $3D
3C:C6FC   8   8   BNE $3C:C709      ; Skip the allocation gate once the latch is set.
3C:C6FE   8   8   LDA $0F
3C:C700   8   8   BIT #$40
3C:C702   8   8   BEQ $3C:C717      ; Until bit 6 is seen, return before the end check.
3C:C704   8   8   INC $3D           ; Set the latch before allocation, making a full pool consume the attempt.
3C:C706   8   8   JSR $C9C8         ; Request subtype zero.
3C:C709   8   8   LDA $0F
3C:C70B   8   8   BPL $3C:C717      ; After a consumed marker, bit 7 selects recovery even if it occurred on that same call.
3C:C70D   8   8   LDA #$04
3C:C70F   8   8   STA $03           ; Switch to phase four.
3C:C711   8   8   LDA #$0F
3C:C713   8   8   JSL $04B967       ; Begin selector $0F.
3C:C717   8   8   RTS
```

### 3C:C718

Schedule a rush after throw recovery.

```asm
; Source    M   X   Instruction       Interpretation
3C:C718   8   8   LDA $0F
3C:C71A   8   8   BPL $3C:C72C      ; Wait for terminal bit 7.
3C:C71C   8   8   STZ $02           ; Enter the facing countdown.
3C:C71E   8   8   LDA #$04
3C:C720   8   8   STA $03           ; Choose action four as the next action.
3C:C722   8   8   LDA #$3C
3C:C724   8   8   STA $39           ; Set 60 facing updates.
3C:C726   8   8   LDA #$00
3C:C728   8   8   JSL $04B967       ; Select script zero.
3C:C72C   8   8   RTS
```

### 3C:C72D

Dispatch rush preparation, travel or wall recovery.

```asm
; Source    M   X   Instruction       Interpretation
3C:C72D   8   8   LDX $03
3C:C72F   8   8   JMP ($C732,X)     ; Three words at $3C:C732 use the nested phase byte.
```

### 3C:C738

Choose signed horizontal speed from facing.

```asm
; Source    M   X   Instruction       Interpretation
3C:C738   8   8   LDA $11
3C:C73A   8   8   BIT #$40
3C:C73C   8   8   BEQ $3C:C742      ; Facing bit 6 clear selects negative speed.
3C:C73E   8   8   LDA #$04
3C:C740   8   8   BRA $3C:C744      ; Right facing supplies integer speed four.
```

### 3C:C742

Store rush velocity and start the windup.

```asm
; Source    M   X   Instruction       Interpretation
3C:C742   8   8   LDA #$FC
3C:C744   8   8   STA $1B           ; Set the high byte to +4 or -4 and clear the low byte, giving exactly four pixels per update.
3C:C746   8   8   STZ $1A
3C:C748   8   8   LDA #$02
3C:C74A   8   8   STA $03           ; Set phase two.
3C:C74C   8   8   STZ $3D           ; Clear the windup latch.
3C:C74E   8   8   LDA #$01
3C:C750   8   8   JSL $04B967       ; Start script one.
3C:C754   8   8   RTS
```

### 3C:C755

Move before consulting the previous player contact.

```asm
; Source    M   X   Instruction       Interpretation
3C:C755   8   8   LDA $3D
3C:C757   8   8   BNE $3C:C765      ; Skip the windup gate once moving.
3C:C759   8   8   LDA $0F
3C:C75B   8   8   BPL $3C:C79F      ; Until bit 7 appears the body stays still.
3C:C75D   8   8   INC $3D           ; Mark movement started.
3C:C75F   8   8   LDA #$02
3C:C761   8   8   JSL $04B967       ; Start the rush animation and continue directly into motion.
3C:C765   8   8   JSL $02D7F3       ; Integrate X first.
3C:C769   8   8   JSR $C97F         ; Service the periodic effect request.
3C:C76C   8   8   LDA $36
3C:C76E   8   8   BEQ $3C:C783      ; Only a clear contact byte proceeds to the wall check.
3C:C770   8   8   JSL $02E13F       ; Turn toward the player after movement.
3C:C774   8   8   LDA #$06
3C:C776   8   8   STA $02           ; Select action six.
3C:C778   8   8   STZ $03
3C:C77A   8   8   STZ $3D           ; Clear the one-shot latch for the lift.
3C:C77C   8   8   LDA #$03
3C:C77E   8   8   JSL $04B967       ; Begin selector three.
3C:C782   8   8   RTS
```

### 3C:C783

Stop the rush on either wall contact.

```asm
; Source    M   X   Instruction       Interpretation
3C:C783   8   8   JSL $04C0F7       ; Resolve terrain at the new position.
3C:C787   8   8   LDA $2B
3C:C789   8   8   BIT #$03
3C:C78B   8   8   BEQ $3C:C79F      ; Continue moving while both side bits are clear.
3C:C78D   8   8   STZ $3D           ; Reset impact state.
3C:C78F   8   8   LDA #$3C
3C:C791   8   8   STA $39           ; Start a 60-update wall wait.
3C:C793   8   8   LDX #$02
3C:C795   8   8   LDY #$01
3C:C797   8   8   JSL $04D577       ; The shake entry at $04:D577 overwrites X with three and Y with one before writing the shake state.
3C:C79B   8   8   LDA #$04
3C:C79D   8   8   STA $03           ; Select phase four, which also signals the magnet through the published action and phase.
3C:C79F   8   8   RTS
```

### 3C:C7A0

Gate player control changes during impact.

```asm
; Source    M   X   Instruction       Interpretation
3C:C7A0   8   8   DEC $39
3C:C7A2   8   8   BEQ $3C:C7C5      ; The countdown always runs first. Zero schedules another throw.
3C:C7A4   8   8   LDA $3D
3C:C7A6   8   8   BEQ $3C:C7B7      ; An untouched latch tests the player contact flags.
3C:C7A8   8   8   LSR A
3C:C7A9   8   8   BCC $3C:C7DB      ; A nonzero even latch skips the remaining control work.
3C:C7AB   8   8   LDA $0A08
3C:C7AE   8   8   BEQ $3C:C7B7      ; An odd latch with zero $0A08 takes the same contact test as latch zero.
3C:C7B0   8   8   INC $3D           ; An odd latch with nonzero $0A08 increments to an even value.
3C:C7B2   8   8   JSL $04D1EF       ; Request release through the shared conditional service.
3C:C7B6   8   8   RTS
```

### 3C:C7B7

Request a player lock during wall recovery.

```asm
; Source    M   X   Instruction       Interpretation
3C:C7B7   8   8   LDA $0A03
3C:C7BA   8   8   BIT #$03          ; Test either of the two player side-contact bits.
3C:C7BC   8   8   BEQ $3C:C7DB      ; No side contact returns.
3C:C7BE   8   8   JSL $04D1CA       ; Request a player lock.
3C:C7C2   8   8   INC $3D           ; Increment the latch, including when an odd latch repeated the test.
3C:C7C4   8   8   RTS
```

### 3C:C7C5

Start the second 60-update interval.

```asm
; Source    M   X   Instruction       Interpretation
3C:C7C5   8   8   LDA #$3C
3C:C7C7   8   8   STA $39           ; Set a fresh facing timer.
3C:C7C9   8   8   LDA #$02
3C:C7CB   8   8   STA $03           ; Store pending action two.
3C:C7CD   8   8   STZ $02           ; Select the facing countdown and reset the impact latch.
3C:C7CF   8   8   STZ $3D
3C:C7D1   8   8   JSL $04D1EF       ; Request player release.
3C:C7D5   8   8   LDA #$00
3C:C7D7   8   8   JSL $04B967       ; Return to selector zero.
3C:C7DB   8   8   RTS
```

### 3C:C7DC

Dispatch lift and follow-up phases.

```asm
; Source    M   X   Instruction       Interpretation
3C:C7DC   8   8   LDX $03
3C:C7DE   8   8   JMP ($C7E1,X)     ; Four words select lift, turn, range test or horizontal punch.
```

### 3C:C7E9

Attempt the vertical carrier exactly once.

```asm
; Source    M   X   Instruction       Interpretation
3C:C7E9   8   8   LDA $3D
3C:C7EB   8   8   BNE $3C:C7F9      ; An existing latch takes the terminal check.
3C:C7ED   8   8   LDA $0F
3C:C7EF   8   8   BIT #$40
3C:C7F1   8   8   BEQ $3C:C80B      ; No marker returns immediately.
3C:C7F3   8   8   JSR $C9A4         ; Request subtype two.
3C:C7F6   8   8   INC $3D           ; Consume the marker even if the pool was full. Return before testing the terminal flag.
3C:C7F8   8   8   RTS
```

### 3C:C7F9

Enter the turn interval after the lift.

```asm
; Source    M   X   Instruction       Interpretation
3C:C7F9   8   8   LDA $0F
3C:C7FB   8   8   BPL $3C:C80B      ; Wait for the terminal marker.
3C:C7FD   8   8   LDA #$02
3C:C7FF   8   8   STA $03           ; Set phase two.
3C:C801   8   8   LDA #$0A
3C:C803   8   8   STA $39           ; Count ten turns.
3C:C805   8   8   LDA #$05
3C:C807   8   8   JSL $04B967       ; Select script five.
3C:C80B   8   8   RTS
```

### 3C:C80C

Turn toward the player for ten updates.

```asm
; Source    M   X   Instruction       Interpretation
3C:C80C   8   8   JSL $02E13F       ; Update facing before decrementing.
3C:C810   8   8   DEC $39
3C:C812   8   8   BNE $3C:C80B      ; Wait until zero.
3C:C814   8   8   LDA #$04
3C:C816   8   8   STA $03           ; Select the range test without running it yet.
3C:C818   8   8   RTS
```

### 3C:C819

Distinguish a horizontal miss from a vertical miss.

```asm
; Source    M   X   Instruction       Interpretation
3C:C819   8   8   JSL $02E13F       ; Refresh facing on every call, including repeated vertical misses.
3C:C81D   8   8   LDY #$38
3C:C81F   8   8   JSL $02DA99       ; $02:DA99 subtracts integer body X from player X, adds 56 and compares the result as unsigned with 112.
3C:C823   8   8   BCS $3C:C83A      ; Carry set goes to $3C:C83A, scheduling a 120-update delay for a horizontal miss.
3C:C825   8   8   LDY #$40
3C:C827   8   8   JSL $02DAB8       ; $02:DAB8 uses integer Y, bias 64 and unsigned limit 128.
3C:C82B   8   8   BCS $3C:C839      ; Carry set goes to $3C:C839, the RTS immediately before the long wait. Action six and phase four are unchanged.
3C:C82D   8   8   LDA #$06
3C:C82F   8   8   STA $03           ; Only simultaneous X and Y success selects phase six.
3C:C831   8   8   STZ $3D           ; Rearm the marker latch.
3C:C833   8   8   LDA #$06
3C:C835   8   8   JSL $04B967       ; Start script six.
3C:C839   8   8   RTS               ; A vertical miss leaves the actor ready to test both axes on the next combat update.
```

### 3C:C83A

Schedule a distant rush on a horizontal miss.

```asm
; Source    M   X   Instruction       Interpretation
3C:C83A   8   8   LDA #$78
3C:C83C   8   8   STA $39           ; Set the timer to 120.
3C:C83E   8   8   LDA #$04
3C:C840   8   8   STA $03           ; Save action four for after the wait.
3C:C842   8   8   STZ $02           ; Select the facing countdown.
3C:C844   8   8   RTS
```

### 3C:C845

Apply contact and attempt a horizontal carrier.

```asm
; Source    M   X   Instruction       Interpretation
3C:C845   8   8   LDA $3D
3C:C847   8   8   BNE $3C:C859      ; An existing latch proceeds to the terminal check.
3C:C849   8   8   LDA $0F
3C:C84B   8   8   BIT #$40
3C:C84D   8   8   BEQ $3C:C86D      ; Bit 6 clear returns without an attempt.
3C:C84F   8   8   JSL $04CD6A       ; Call the player damage service before checking the projectile pool.
3C:C853   8   8   JSR $C9B6         ; Attempt subtype four even though the earlier service already ran.
3C:C856   8   8   INC $3D           ; Consume the marker regardless of allocation.
3C:C858   8   8   RTS
```

### 3C:C859

Schedule a closer rush after the punch.

```asm
; Source    M   X   Instruction       Interpretation
3C:C859   8   8   LDA $0F
3C:C85B   8   8   BPL $3C:C86D      ; Wait for terminal bit 7.
3C:C85D   8   8   LDA #$3C
3C:C85F   8   8   STA $39           ; Set 60 facing updates.
3C:C861   8   8   LDA #$04
3C:C863   8   8   STA $03           ; Choose rush as the next action.
3C:C865   8   8   STZ $02           ; Enter the common countdown.
3C:C867   8   8   LDA #$00
3C:C869   8   8   JSL $04B967       ; Return to selector zero.
3C:C86D   8   8   RTS
```

### 3C:C86E

Choose the result path using the stored lethal hit decision.

```asm
; Source    M   X   Instruction       Interpretation
3C:C86E   8   8   LDA $3D
3C:C870   8   8   BEQ $3C:C877      ; Zero selects destruction.
3C:C872   8   8   LDX $3A
3C:C874   8   8   JMP ($C888,X)     ; A nonzero latch dispatches the retreat phases at even offsets.
```

### 3C:C877

Dispatch the destruction phases.

```asm
; Source    M   X   Instruction       Interpretation
3C:C877   8   8   LDX $3A
3C:C879   8   8   JMP ($C87C,X)     ; The table shares three targets with retreat.
```

### 3C:C894

Prepare the result scene and turn the player.

```asm
; Source    M   X   Instruction       Interpretation
3C:C894   8   8   LDA #$1E
3C:C896   8   8   STA $39           ; Set a 30-update delay.
3C:C898   8   8   LDA $38
3C:C89A   8   8   TSB $11           ; Merge the cached body flags.
3C:C89C   8   8   STZ $1F1F         ; Clear both bytes of the active boss reference.
3C:C89F   8   8   STZ $1F20
3C:C8A2   8   8   LDA #$40
3C:C8A4   8   8   TRB $0A41         ; First clear player facing.
3C:C8A7   8   8   JSL $02E13F
3C:C8AB   8   8   LDA $11
3C:C8AD   8   8   AND #$40
3C:C8AF   8   8   EOR #$40
3C:C8B1   8   8   ORA $0A41
3C:C8B4   8   8   STA $0A41         ; Merge the inverse of body bit 6 into player flags.
3C:C8B7   8   8   LDA #$02
3C:C8B9   8   8   STA $3A           ; Phase two counts down to the chosen dialogue.
3C:C8BB   8   8   BRA $3C:C927
```

### 3C:C8BD

Delay, then request the destruction dialogue.

```asm
; Source    M   X   Instruction       Interpretation
3C:C8BD   8   8   DEC $39
3C:C8BF   8   8   BNE $3C:C927      ; Continue the common update until the count reaches zero.
3C:C8C1   8   8   LDA #$04
3C:C8C3   8   8   STA $3A
3C:C8C5   8   8   LDA #$37
3C:C8C7   8   8   STA $1F56         ; Publish $37 and pass the same byte through scratch $0008.
3C:C8CA   8   8   STA $0008
3C:C8CD   8   8   JSL $02FCB1       ; Request dialogue after advancing to phase four.
3C:C8D1   8   8   BRA $3C:C927
```

### 3C:C8D3

Delay, then request the retreat dialogue.

```asm
; Source    M   X   Instruction       Interpretation
3C:C8D3   8   8   DEC $39
3C:C8D5   8   8   BNE $3C:C927
3C:C8D7   8   8   LDA #$04
3C:C8D9   8   8   STA $3A
3C:C8DB   8   8   STA $3B           ; Copy phase four to the adjacent byte as well.
3C:C8DD   8   8   LDA #$36
3C:C8DF   8   8   STA $0008
3C:C8E2   8   8   STA $1F56         ; Publish $36 for retreat.
3C:C8E5   8   8   JSL $02FCB1       ; Both paths use the same request helper.
3C:C8E9   8   8   BRA $3C:C927
```

### 3C:C8EB

Poll the dialogue status sign bit.

```asm
; Source    M   X   Instruction       Interpretation
3C:C8EB   8   8   LDA $1F3F
3C:C8EE   8   8   BMI $3C:C8F6      ; A negative status keeps the scene waiting.
3C:C8F0   8   8   LDA #$06
3C:C8F2   8   8   STA $3A           ; With bit 7 clear, schedule the result write for phase six.
3C:C8F4   8   8   BRA $3C:C927
```

### 3C:C8F6

Maintain the scene during dialogue.

```asm
; Source    M   X   Instruction       Interpretation
3C:C8F6   8   8   LDA #$00
3C:C8F8   8   8   STA $0000
3C:C8FB   8   8   LDA #$0A
3C:C8FD   8   8   STA $0001
3C:C900   8   8   STZ $0002
3C:C903   8   8   JSL $02E24B       ; The helper receives byte parameters zero, ten and zero.
3C:C907   8   8   JSL $02D636
3C:C90B   8   8   JSL $04B94A       ; Run the script update before the final transfer.
3C:C90F   8   8   JML $04BCA2
```

### 3C:C913

Commit the destroyed outcome and begin the effect phase.

```asm
; Source    M   X   Instruction       Interpretation
3C:C913   8   8   STZ $00CB         ; Clear three bytes at $CB through $CD.
3C:C916   8   8   STZ $00CC
3C:C919   8   8   STZ $00CD
3C:C91C   8   8   LDA #$0C
3C:C91E   8   8   TSB $1FD8         ; Set both resolved bit 2 and destroyed bit 3.
3C:C921   8   8   LDA #$08
3C:C923   8   8   STA $3A           ; Select phase eight.
3C:C925   8   8   STA $0B           ; Copy eight into the body parameter as well.
3C:C927   8   8   JML $02D636       ; Common tail for the waiting and transition paths.
```

### 3C:C92B

Check the remaining effect delay.

```asm
; Source    M   X   Instruction       Interpretation
3C:C92B   8   8   LDA $39
3C:C92D   8   8   BEQ $3C:C933      ; A zero timer goes directly to the effect routine.
3C:C92F   8   8   DEC $39           ; A nonzero value costs a full call, even on its final decrement.
3C:C931   8   8   BRA $3C:C927
```

### 3C:C933

Advance the destruction effect until it signals completion.

```asm
; Source    M   X   Instruction       Interpretation
3C:C933   8   8   JSL $3FE1C9       ; Call the bank-$3F effect service.
3C:C937   8   8   LDA $34
3C:C939   8   8   BPL $3C:C943      ; A nonnegative +$34 leaves this phase running.
3C:C93B   8   8   LDA #$0A
3C:C93D   8   8   STA $3A
3C:C93F   8   8   LDA #$1E
3C:C941   8   8   STA $39           ; Start a fresh 30-update delay for phase ten.
3C:C943   8   8   RTL
```

### 3C:C944

Finish either outcome, restore the room and retire the body.

```asm
; Source    M   X   Instruction       Interpretation
3C:C944   8   8   DEC $39
3C:C946   8   8   BNE $3C:C943      ; Only a decrement to zero enters cleanup. Retreat reuses the last step value.
3C:C948   8   8   REP #$10
3C:C94A   8  16   LDX #$00A0
3C:C94D   8  16   LDY #$001C
3C:C950   8  16   JSL $01804A       ; Call with 16-bit X = $00A0 and Y = $001C.
3C:C954   8  16   SEP #$10
3C:C956   8   8   LDX $1FAE
3C:C959   8   8   LDA $890B,X       ; Index the stage command table after restoring 8-bit indexes.
3C:C95C   8   8   JSL $0084BC
3C:C960   8   8   JSL $04D1EF
3C:C964   8   8   LDA #$81
3C:C966   8   8   TRB $1F5F         ; Release bits 7 and 0.
3C:C969   8   8   STZ $1F2C         ; Clear the encounter byte.
3C:C96C   8   8   SEP #$10
3C:C96E   8   8   JML $02D928       ; Hand the body to the common removal service.
```

### 3C:C972

Commit the retreated outcome.

```asm
; Source    M   X   Instruction       Interpretation
3C:C972   8   8   LDA #$04
3C:C974   8   8   TSB $1FD8         ; Set resolved bit 2 without setting destroyed bit 3.
3C:C977   8   8   JML $05A9B2       ; Initialize the shared departure motion.
```

### 3C:C97B

Advance the retreat phase.

```asm
; Source    M   X   Instruction       Interpretation
3C:C97B   8   8   JML $05A9CB       ; The shared service controls the transition to phase ten.
```

### 05:A9B2

Initialize the retreat distance, baseline and step.

```asm
; Source    M   X   Instruction       Interpretation
05:A9B2   8   8   REP #$20
05:A9B4  16   8   LDA #$0001
05:A9B7  16   8   STA $3B           ; Write the 16-bit distance one to +$3B.
05:A9B9  16   8   LDA $08
05:A9BB  16   8   STA $1C           ; Preserve the current integer Y in the former vertical velocity field.
05:A9BD  16   8   SEP #$20
05:A9BF   8   8   LDA #$01
05:A9C1   8   8   STA $39           ; Set the eight-bit step to one.
05:A9C3   8   8   LDA #$08
05:A9C5   8   8   STA $3A           ; Phase eight begins on the next call.
05:A9C7   8   8   JML $02D636
```

### 05:A9CB

Double the retreat step on an eight-count boundary, then choose a side of the baseline.

```asm
; Source    M   X   Instruction       Interpretation
05:A9CB   8   8   LDA $09CC
05:A9CE   8   8   BIT #$07
05:A9D0   8   8   BNE $05:A9D4
05:A9D2   8   8   ASL $39           ; The byte doubles when the low three global counter bits are clear.
05:A9D4   8   8   LSR A             ; Use the low counter bit for the branch.
05:A9D5   8   8   REP #$20
05:A9D7  16   8   BCC $05:A9EA      ; Even counts go to the upper position without changing the distance.
05:A9D9  16   8   LDA $39
05:A9DB  16   8   AND #$00FF
05:A9DE  16   8   CLC
05:A9DF  16   8   ADC $3B           ; Odd counts add the zero-extended step to the distance.
05:A9E1  16   8   STA $3B
05:A9E3  16   8   CLC
05:A9E4  16   8   ADC $1C
05:A9E6  16   8   STA $08           ; Write baseline plus distance.
05:A9E8  16   8   BRA $05:AA00
```

### 05:A9EA

Check the upper position against the live camera.

```asm
; Source    M   X   Instruction       Interpretation
05:A9EA  16   8   LDA $1C
05:A9EC  16   8   SEC
05:A9ED  16   8   SBC $3B
05:A9EF  16   8   STA $08           ; Write baseline minus distance.
05:A9F1  16   8   CLC
05:A9F2  16   8   ADC #$0030
05:A9F5  16   8   CMP $1E60         ; Compare Y plus 48 to camera Y as unsigned words.
05:A9F8  16   8   BCS $05:AA00
05:A9FA  16   8   SEP #$20
05:A9FC   8   8   LDA #$0A
05:A9FE   8   8   STA $3A           ; Strictly below the camera coordinate selects phase ten. The step remains in the countdown byte.
05:AA00   8   8   SEP #$20          ; The two incoming branches from $05:A9E8 and $05:A9F8 still have 16-bit A. Fallthrough already has 8-bit A. SEP #$20 has fixed length and joins both paths at 8-bit A.
05:AA02   8   8   JML $02D636
```

### 3C:C97F

Gate the moving-rush effect on the low two bits of $09CB.

```asm
; Source    M   X   Instruction       Interpretation
3C:C97F   8   8   LDA $09CB
3C:C982   8   8   AND #$03
3C:C984   8   8   BNE $3C:C9A3      ; Skip three counter residues.
3C:C986   8   8   REP #$20
3C:C988  16   8   LDA #$0022
3C:C98B  16   8   STA $0000
3C:C98E  16   8   LDA #$0024
3C:C991  16   8   STA $0002
3C:C994  16   8   STA $0004
3C:C997  16   8   LDA #$00C0
3C:C99A  16   8   STA $0006         ; The four parameter words are $22, $24, $24 and $C0.
3C:C99D  16   8   SEP #$20
3C:C99F   8   8   JSL $02DF8A       ; Request the effect with the accumulator restored to eight bits.
3C:C9A3   8   8   RTS
```

### 3C:C9A4

Attempt to allocate the lift carrier.

```asm
; Source    M   X   Instruction       Interpretation
3C:C9A4   8   8   REP #$10
3C:C9A6   8  16   JSL $02D8DE       ; A free projectile record is returned in 16-bit X with Z set.
3C:C9AA   8  16   BNE $3C:C9D6      ; A failed allocation bypasses the builder.
3C:C9AC   8  16   JSR $C9D9
3C:C9AF   8  16   LDA #$02
3C:C9B1   8  16   STA $000B,X       ; Subtype two selects vertical carry.
3C:C9B4   8  16   BRA $3C:C9D6
```

### 3C:C9B6

Attempt to allocate the horizontal carrier.

```asm
; Source    M   X   Instruction       Interpretation
3C:C9B6   8   8   REP #$10
3C:C9B8   8  16   JSL $02D8DE
3C:C9BC   8  16   BNE $3C:C9D6      ; Failure takes the same width-restoring exit.
3C:C9BE   8  16   JSR $C9D9
3C:C9C1   8  16   LDA #$04
3C:C9C3   8  16   STA $000B,X       ; Subtype four selects horizontal carry.
3C:C9C6   8  16   BRA $3C:C9D6
```

### 3C:C9C8

Attempt to allocate the magnet.

```asm
; Source    M   X   Instruction       Interpretation
3C:C9C8   8   8   REP #$10
3C:C9CA   8  16   JSL $02D8DE
3C:C9CE   8  16   BNE $3C:C9D6      ; A full pool silently discards the request.
3C:C9D0   8  16   JSR $C9D9
3C:C9D3   8  16   STZ $000B,X       ; Subtype zero selects the magnet.
3C:C9D6   8  16   SEP #$30          ; All three wrappers restore eight-bit A and indexes.
3C:C9D8   8   8   RTS
```

### 3C:C9D9

Initialize a new projectile record from the Byte body.

```asm
; Source    M   X   Instruction       Interpretation
3C:C9D9   8  16   REP #$10
3C:C9DB   8  16   INC $0000,X       ; Increment the free slot status.
3C:C9DE   8  16   LDA #$1F
3C:C9E0   8  16   STA $000A,X       ; Write the shared projectile ID $1F.
3C:C9E3   8  16   LDA $16
3C:C9E5   8  16   STA $0016,X
3C:C9E8   8  16   LDA $11
3C:C9EA   8  16   ORA $38
3C:C9EC   8  16   STA $0011,X       ; Combine live and stored flags.
3C:C9EF   8  16   LDA #$1B
3C:C9F1   8  16   STA $0028,X       ; Set the receiver to $1B.
3C:C9F4   8  16   LDA $18
3C:C9F6   8  16   STA $0018,X
3C:C9F9   8  16   LDA #$08
3C:C9FB   8  16   STA $0012,X       ; Set +$12 to eight.
3C:C9FE   8  16   REP #$20
3C:CA00  16  16   LDA $11
3C:CA02  16  16   BIT #$0040        ; Use body facing bit 6 for the horizontal offset.
3C:CA05  16  16   BEQ $3C:CA0C
3C:CA07  16  16   LDA #$001C        ; Right-facing starts 28 pixels ahead.
3C:CA0A  16  16   BRA $3C:CA0F
```

### 3C:CA0C

Finish launch coordinates and retain the direct page of the owner.

```asm
; Source    M   X   Instruction       Interpretation
3C:CA0C  16  16   LDA #$FFE4        ; Left-facing offset is minus 28.
3C:CA0F  16  16   CLC
3C:CA10  16  16   ADC $05
3C:CA12  16  16   STA $0005,X       ; Write child X as a full word.
3C:CA15  16  16   LDA $08
3C:CA17  16  16   SEC
3C:CA18  16  16   SBC #$0002
3C:CA1B  16  16   STA $0008,X       ; Start two pixels above the body.
3C:CA1E  16  16   TDC
3C:CA1F  16  16   STA $0038,X       ; Store the body direct page as the child owner word.
3C:CA22  16  16   SEP #$20          ; Restore eight-bit A and keep 16-bit X for the caller.
3C:CA24   8  16   RTS
```

### 80:DCB9

Resolve the child by projectile ID in program bank $80.

```asm
; Source    M   X   Instruction       Interpretation
80:DCB9   8   8   LDA $0A
80:DCBB   8   8   ASL A             ; Double $1F to byte offset $3E.
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; Select word $F9D4 in the projectile table.
```

### 80:F9D4

Call the projectile handler and return within bank $80.

```asm
; Source    M   X   Instruction       Interpretation
80:F9D4   8   8   JSL $05B333       ; The operand is a three-byte pointer into bank $05.
80:F9D8   8   8   RTS
```

### 05:B333

Dispatch six projectile modes.

```asm
; Source    M   X   Instruction       Interpretation
05:B333   8   8   LDX $01
05:B335   8   8   JMP ($B338,X)     ; The mode byte is already a word-table offset.
```

### 05:B344

Gate an ordinary subtype update in mode six.

```asm
; Source    M   X   Instruction       Interpretation
05:B344   8   8   LDA $33
05:B346   8   8   BMI $05:B34C      ; Negative status selects the common service immediately.
05:B348   8   8   DEC $30
05:B34A   8   8   BNE $05:B35A      ; A nonzero remaining count allows a subtype update.
05:B34C   8   8   JML $02DB3F
```

### 05:B350

Force the secondary phase in mode eight.

```asm
; Source    M   X   Instruction       Interpretation
05:B350   8   8   LDA #$02
05:B352   8   8   STA $02           ; Set +$02 before entering the subtype update.
05:B354   8   8   BRA $05:B35A
```

### 05:B356

Delegate mode ten.

```asm
; Source    M   X   Instruction       Interpretation
05:B356   8   8   JML $02DDF6       ; Exit through the common bank-$02 service.
```

### 05:B35A

Continue a special mode through the active subtype table.

```asm
; Source    M   X   Instruction       Interpretation
05:B35A   8   8   JMP $B3FF         ; Jump without a new return frame.
```

### 05:B35D

Dispatch initializers by the subtype selected at launch.

```asm
; Source    M   X   Instruction       Interpretation
05:B35D   8   8   LDX $0B
05:B35F   8   8   JMP ($B362,X)     ; No further multiplication of +$0B occurs.
```

### 05:B368

Start the flying magnet and choose the horizontal sign.

```asm
; Source    M   X   Instruction       Interpretation
05:B368   8   8   LDA #$02
05:B36A   8   8   STA $01           ; Enter active mode two.
05:B36C   8   8   LDA $11
05:B36E   8   8   BIT #$40          ; Bit 6 selects positive velocity.
05:B370   8   8   BEQ $05:B376
05:B372   8   8   LDA #$04          ; Rightward speed is four pixels per movement step.
05:B374   8   8   BRA $05:B378
```

### 05:B376

Install the magnet velocity, bounds and script.

```asm
; Source    M   X   Instruction       Interpretation
05:B376   8   8   LDA #$FC          ; Negative high byte selects leftward motion.
05:B378   8   8   STA $1B
05:B37A   8   8   STZ $1A           ; Clear the fractional velocity byte.
05:B37C   8   8   LDA #$4B
05:B37E   8   8   STA $20
05:B380   8   8   LDA #$EE
05:B382   8   8   STA $21           ; Bounds pointer $EE4B uses the ordinary data bank.
05:B384   8   8   LDA #$0B
05:B386   8   8   JML $04B967       ; Start script eleven.
```

### 05:B38A

Test player HP before a vertical carry.

```asm
; Source    M   X   Instruction       Interpretation
05:B38A   8   8   LDA $09FF
05:B38D   8   8   BNE $05:B394      ; A nonzero raw byte permits setup.
05:B38F   8   8   LDA #$04
05:B391   8   8   STA $01           ; Otherwise defer removal to mode four.
05:B393   8   8   RTL
```

### 05:B394

Seed an upward carrier at the player position.

```asm
; Source    M   X   Instruction       Interpretation
05:B394   8   8   LDA #$40
05:B396   8   8   TSB $00           ; Merge status bit 6.
05:B398   8   8   LDA #$02
05:B39A   8   8   STA $01
05:B39C   8   8   LDA #$02
05:B39E   8   8   STA $26
05:B3A0   8   8   STA $27           ; Initialize both +$26 and +$27 to two.
05:B3A2   8   8   REP #$20
05:B3A4  16   8   LDA #$0800
05:B3A7  16   8   STA $1C           ; Initial upward velocity is $0800.
05:B3A9  16   8   STZ $1A
05:B3AB  16   8   LDA #$EE41
05:B3AE  16   8   STA $20           ; Select the carrier bounds at $EE41.
05:B3B0  16   8   LDA $09DD
05:B3B3  16   8   STA $05
05:B3B5  16   8   LDA $09E0
05:B3B8  16   8   STA $08           ; Replace both launch coordinates with player coordinates.
05:B3BA  16   8   SEP #$20
05:B3BC   8   8   LDA #$10
05:B3BE   8   8   STA $1E           ; Set acceleration to $10 subpixels per movement update.
05:B3C0   8   8   RTL
```

### 05:B3C1

Test player HP before a slam.

```asm
; Source    M   X   Instruction       Interpretation
05:B3C1   8   8   LDA $09FF
05:B3C4   8   8   BNE $05:B3CB      ; Only nonzero HP reaches initialization.
05:B3C6   8   8   LDA #$04
05:B3C8   8   8   STA $01           ; Zero schedules removal.
05:B3CA   8   8   RTL
```

### 05:B3CB

Prepare horizontal carry and select its direction.

```asm
; Source    M   X   Instruction       Interpretation
05:B3CB   8   8   LDA #$40
05:B3CD   8   8   TSB $00           ; Set status bit 6 as in vertical carry.
05:B3CF   8   8   LDA #$02
05:B3D1   8   8   STA $01
05:B3D3   8   8   LDA #$02
05:B3D5   8   8   STA $26
05:B3D7   8   8   STA $27           ; Use two for both adjacent bytes again.
05:B3D9   8   8   LDA $11
05:B3DB   8   8   BIT #$40
05:B3DD   8   8   BEQ $05:B3E3
05:B3DF   8   8   LDA #$06          ; Rightward speed is six pixels per update.
05:B3E1   8   8   BRA $05:B3E5
```

### 05:B3E3

Finish horizontal velocity and center on the player.

```asm
; Source    M   X   Instruction       Interpretation
05:B3E3   8   8   LDA #$FA          ; The other high byte is minus six.
05:B3E5   8   8   STA $1B
05:B3E7   8   8   STZ $1A
05:B3E9   8   8   REP #$20
05:B3EB  16   8   STZ $1C           ; Clear vertical velocity.
05:B3ED  16   8   LDA #$EE41
05:B3F0  16   8   STA $20           ; Use the same carrier bounds.
05:B3F2  16   8   LDA $09DD
05:B3F5  16   8   STA $05
05:B3F7  16   8   LDA $09E0
05:B3FA  16   8   STA $08           ; Player Y replaces the launch Y after the X copy.
05:B3FC  16   8   SEP #$20
05:B3FE   8   8   RTL
```

### 05:B3FF

Dispatch active projectile updates.

```asm
; Source    M   X   Instruction       Interpretation
05:B3FF   8   8   LDX $0B
05:B401   8   8   JMP ($B404,X)     ; The same subtype selects movement and contact handling.
```

### 05:B40A

Test the published boss mode before a magnet update.

```asm
; Source    M   X   Instruction       Interpretation
05:B40A   8   8   LDA $1F54
05:B40D   8   8   CMP #$04
05:B40F   8   8   BNE $05:B414      ; Only primary mode four takes this exit.
05:B411   8   8   STA $01           ; Copy four to the projectile mode for removal.
05:B413   8   8   RTL
```

### 05:B414

Choose the magnet phase.

```asm
; Source    M   X   Instruction       Interpretation
05:B414   8   8   LDX $02
05:B416   8   8   JMP ($B419,X)     ; Phase zero flies and phase two is attached.
```

### 05:B41D

Move horizontally and detect a wall through the terrain service.

```asm
; Source    M   X   Instruction       Interpretation
05:B41D   8   8   JSL $02D7F3
05:B421   8   8   JSL $04C0F7       ; Resolve terrain after movement.
05:B425   8   8   LDA $2B
05:B427   8   8   BIT #$03          ; Either lateral contact bit starts attachment.
05:B429   8   8   BEQ $05:B43D
05:B42B   8   8   LDA #$02
05:B42D   8   8   STA $02           ; Set the magnet phase to two.
05:B42F   8   8   LDA #$E0
05:B431   8   8   STA $3A
05:B433   8   8   LDA #$01
05:B435   8   8   STA $3B           ; Write $01E0 as low then high byte, giving 480 updates.
05:B437   8   8   LDA #$0C
05:B439   8   8   JSL $04B967       ; Select script twelve.
05:B43D   8   8   JSL $02D636       ; Both flying and newly attached paths still run the common update.
05:B441   8   8   JML $04B94A
```

### 05:B445

Check lifetime and the owner impact phase before pushing.

```asm
; Source    M   X   Instruction       Interpretation
05:B445   8   8   REP #$20
05:B447  16   8   DEC $3A           ; Decrement the full 16-bit timer.
05:B449  16   8   SEP #$20
05:B44B   8   8   BEQ $05:B46D      ; The zero result survives the accumulator width change.
05:B44D   8   8   LDA $1F55
05:B450   8   8   CMP #$04
05:B452   8   8   BNE $05:B45B
05:B454   8   8   LDA $1F56
05:B457   8   8   CMP #$04
05:B459   8   8   BEQ $05:B46D      ; Action four plus substate four ends the magnet.
05:B45B   8   8   LDA $0A03
05:B45E   8   8   BIT #$03          ; Either lateral player contact bit suppresses displacement.
05:B460   8   8   BNE $05:B465
05:B462   8   8   JSR $B4E0         ; Repel using integer low bytes.
05:B465   8   8   JSL $02D636
05:B469   8   8   JML $04B94A
```

### 05:B46D

End an attached magnet.

```asm
; Source    M   X   Instruction       Interpretation
05:B46D   8   8   LDA #$04
05:B46F   8   8   STA $01           ; Select the removal mode.
05:B471   8   8   JML $04D6E0       ; Use the effect service on this exit.
```

### 05:B475

Move a vertical carrier or select the post-impact hold.

```asm
; Source    M   X   Instruction       Interpretation
05:B475   8   8   LDA $02
05:B477   8   8   BNE $05:B4A2      ; Any nonzero secondary phase uses the hold path.
05:B479   8   8   DEC $22
05:B47B   8   8   DEC $24
05:B47D   8   8   JSL $02D6F8       ; Use vertical motion with acceleration.
05:B481   8   8   JSL $04C0F7
05:B485   8   8   LDA $2B
05:B487   8   8   BIT #$0B          ; Either side or the ceiling can stop the lift.
05:B489   8   8   BEQ $05:B497
05:B48B   8   8   LDA #$04
05:B48D   8   8   STA $02           ; Store hold phase four.
05:B48F   8   8   LDA #$14
05:B491   8   8   STA $3A           ; Set 20 hold updates.
05:B493   8   8   JML $04CD6A       ; Transfer to the damage helper without copying Y on this branch.
```

### 05:B497

Copy only the vertical carrier Y during free travel.

```asm
; Source    M   X   Instruction       Interpretation
05:B497   8   8   LDA $08
05:B499   8   8   STA $09E0         ; Write the low player Y byte.
05:B49C   8   8   LDA $09
05:B49E   8   8   STA $09E1         ; Write the high byte without changing X.
05:B4A1   8   8   RTL
```

### 05:B4A2

Keep copying Y throughout the hold.

```asm
; Source    M   X   Instruction       Interpretation
05:B4A2   8   8   LDA $08
05:B4A4   8   8   STA $09E0
05:B4A7   8   8   LDA $09
05:B4A9   8   8   STA $09E1         ; Repeat the Y copy even on the final hold update.
05:B4AC   8   8   DEC $3A           ; Only then decrement the byte counter.
05:B4AE   8   8   BNE $05:B4B4
05:B4B0   8   8   LDA #$04
05:B4B2   8   8   STA $01           ; On zero schedule removal.
05:B4B4   8   8   RTL
```

### 05:B4B5

Move the slam carrier until either lateral contact bit is set.

```asm
; Source    M   X   Instruction       Interpretation
05:B4B5   8   8   DEC $22
05:B4B7   8   8   JSL $02D7F3       ; Move horizontally before testing terrain.
05:B4BB   8   8   JSL $04C0F7
05:B4BF   8   8   LDA $2B
05:B4C1   8   8   BIT #$03
05:B4C3   8   8   BEQ $05:B4CD      ; Only the no-contact path copies coordinates.
05:B4C5   8   8   LDA #$04
05:B4C7   8   8   STA $01           ; On contact schedule removal immediately.
05:B4C9   8   8   JML $04CD6A       ; Transfer to the same damage service without a hold.
```

### 05:B4CD

Synchronize both player coordinates during a free slam step.

```asm
; Source    M   X   Instruction       Interpretation
05:B4CD   8   8   REP #$20
05:B4CF  16   8   LDA $05
05:B4D1  16   8   STA $09DD         ; Write full player X.
05:B4D4  16   8   LDA $08
05:B4D6  16   8   STA $09E0         ; Write full player Y.
05:B4D9  16   8   SEP #$20
05:B4DB   8   8   RTL
```

### 05:B4DC

Retire projectile mode four.

```asm
; Source    M   X   Instruction       Interpretation
05:B4DC   8   8   JML $02D933       ; Transfer to common projectile removal.
```

### 05:B4E0

Choose repulsion direction from the sign of the magnet X low byte.

```asm
; Source    M   X   Instruction       Interpretation
05:B4E0   8   8   LDA $05
05:B4E2   8   8   BPL $05:B4F1      ; The left half of the page uses a positive push.
05:B4E4   8   8   LDA #$FF
05:B4E6   8   8   STA $0000         ; The right half uses minus one.
05:B4E9   8   8   LDA #$F0
05:B4EB   8   8   SEC
05:B4EC   8   8   SBC $09DD         ; Right-hand distance is $F0 minus player X low, modulo 256.
05:B4EF   8   8   BRA $05:B4FC
```

### 05:B4F1

Select a distance band, then change only the low byte of player X.

```asm
; Source    M   X   Instruction       Interpretation
05:B4F1   8   8   LDA #$01
05:B4F3   8   8   STA $0000
05:B4F6   8   8   LDA $09DD
05:B4F9   8   8   SEC
05:B4FA   8   8   SBC #$10          ; Left-hand distance is player X low minus $10, modulo 256.
05:B4FC   8   8   CMP #$48
05:B4FE   8   8   BCS $05:B522      ; Unsigned distance at least 72 skips the push.
05:B500   8   8   CMP #$32
05:B502   8   8   BCS $05:B51B      ; Distances 50 through 71 use a four-count gate.
05:B504   8   8   CMP #$1E
05:B506   8   8   BCS $05:B513      ; Distances 30 through 49 use a two-count gate.
05:B508   8   8   LDA $0000
05:B50B   8   8   CLC
05:B50C   8   8   ADC $09DD
05:B50F   8   8   STA $09DD         ; Distances below 30 always receive one pixel. The high byte is untouched.
05:B512   8   8   RTS
```

### 05:B513

Apply the middle band on even counter values.

```asm
; Source    M   X   Instruction       Interpretation
05:B513   8   8   LDA $09CC
05:B516   8   8   AND #$01
05:B518   8   8   BEQ $05:B508      ; Push only when global bit zero is clear.
05:B51A   8   8   RTS
```

### 05:B51B

Apply the far band on counter values divisible by four.

```asm
; Source    M   X   Instruction       Interpretation
05:B51B   8   8   LDA $09CC
05:B51E   8   8   AND #$03
05:B520   8   8   BEQ $05:B508      ; Both low bits must clear to push.
05:B522   8   8   RTS
```

## Sources

- `docs/bosses/encounters/X3-Byte.md`
- `docs/bosses/X3.md`
- `docs/levels/native-stage-variants.md`
- `XSharp.Bosses.X3/ByteOfficer.cs`
- `XSharp.Bosses.X3/ByteAttack.cs`
- `XSharp.Bosses.X3/Controllers/ByteControl.cs`
- `XSharp.Bosses.X3/PoliceOfficer.cs`
- `XSharp/Engine/StageProgress.cs`
- `XSharp/Engine/Games/X3PoliceEncounter.cs`
- `XSharp.Tests/ByteRoomTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/01.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/02.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/03.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/04.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/05.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/06.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/07.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/08.xlevel`

## Open questions

- Static review of the local USA revision. The eight placements do not prove that admission succeeds in a particular playthrough. The bank-$80 directory is the mirror of the low program-bank code and the ordinary absolute data loads assume DBR $06.
- PoliceOfficer.Enter derives retry from an existing session encounter. Native code checks the separate $1FB2 bit 3 after admission. PoliceOfficer also precomputes a floor from tile samples, while the original tests the terrain during descent. Retry flag histories and room-specific contacts require captures.
- ByteControl.Advance merges horizontal and vertical misses into AimRush. ByteRoomTests explicitly expects a 120-update delay at dx = 0 and dy = 64. The ROM branches directly to RTS there. A useful comparison holds X at zero separation and changes Y from 64 to 63 on the next update. Native action six can then enter punch phase six. The controller is still counting down.
- ByteControl faces right only for target.X > X. The native facing helper treats equal integer X as right. ByteOfficer.UpdateEncounter tests player contact before scanning weapons, while this ROM handler checks weapons first and can skip refreshing +$36 on a surviving hit. Timing of simultaneous hits was not measured.
- ByteControl measures retreat from the floor using a local timer and a Y threshold of -64. The ROM uses the entry Y, the global $09CC counter and an unsigned comparison of Y plus 48 against camera Y. The arrival phase of the counter and the reused step countdown matter for room release. No frame trace was run.
- ByteAttack.UpdateMagnet clamps at room X values 8 and 248. The ROM uses resolved terrain and a page-relative low-byte calculation. Player side contacts, magnet placement and alignment to $09CC need an in-room trace. The shown magnet code tests the global owner status, whereas the port also validates a live owner reference.
- ByteAttack.UpdateCarrier uses a single tile probe and explicit capture ownership. The vertical hold in this controller only decrements the timer, while native code rewrites player Y on each hold call. Actual final positions depend on collision resolution, damage and player update order. No capture, slot exhaustion or release timing was replayed.

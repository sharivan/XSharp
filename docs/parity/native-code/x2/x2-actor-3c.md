# X2 — Wheel Gator admission, combat and rematch routing

X2 USA, headerless SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Type 3 ID $3C enters the body at $03:B65D. The two parameter-zero placements are stage $08 index 143 at (3968,1384) and stage $0C index 21 at (896,1384). Each follows an ID $45 arena marker at the same point, indices 142 and 20 respectively. The body selects its own camera-relative spawn coordinates and branches on stage $0C for rematch admission and completion. The loader polls only the low byte at $0040. The transition from 32 HP to active combat waits for a further fill timer expiration. Active dispatch chooses an action before checking player and weapon contact. The initial dive bypasses the choice-history write. A forced guard that repeats the previous accepted choice falls back to the random path. The alternate random row writes absolute scratch $00:0037, leaving the slot's +$37 unchanged. The volley loads $FFFA but explicitly clears the child's Y offset. Only an allocated debris slot consumes the two random words.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Boss direct page | +$01 | 1 | Main byte offsets 0, 2 and 4 for admission, combat and defeat. | `03:B668`, `03:B6C4`, `03:B7C1`, `03:B849` |
| Boss direct page | +$02 | 1 | Even action offset. Interpreted against the admission table first, then against the eight-word combat table. Cleared on defeat. | `03:B673`, `03:B6A9`, `03:B6C8`, `03:B7C5`, `03:B7E9`, `03:B832`, `03:B84B`, `03:B8C2` |
| Boss direct page | +$03 | 1 | Even phase offset under the current action. The introduction and recoil read different tables. | `03:B721`, `03:B735`, `03:B7C7`, `03:B8D6`, `03:B8ED` |
| Boss direct page | +$0B | 1 | Role selector. The low seven bits are used directly as a byte offset. Both stage records supply zero. | `03:B65D`, `03:B65F`, `03:B661` |
| Boss direct page | +$27 | 1 | Health in the low seven bits. Fill sets bit 7, then masks it off on the next test. The terminal check requires equality with 32. | `03:B6D6`, `03:B7AB`, `03:B7AD`, `03:B7B1`, `03:B7B6`, `03:B812`, `03:B8A3` |
| Boss direct page | +$28 | 1 | Weapon response row. Current action selects $0F or $10, and the hit timer can override it with five. | `03:B7F4`, `03:B7F8`, `03:B7FC`, `03:B802`, `03:B804` |
| Boss direct page | +$34 | 1 | Reusable countdown. The fill phase waits 60 eligible calls and subsequently tests health every two calls. | `03:B79D`, `03:B7A3`, `03:B7A9` |
| Boss direct page | +$35 | 1 | Hit timer. Set to 60 after a surviving hit and decremented within the same post-action tail. | `03:B6D8`, `03:B7FE`, `03:B81A`, `03:BFFB` |
| Boss direct page | +$36 | 1 | Saved attribute bits masked by $0E. The live pass restores these bits before running an action. | `03:B6D0`, `03:B7E5`, `03:B853`, `03:BFEC` |
| Boss direct page | +$37 | 1 | Cleared in stage eight and set to eight elsewhere. A nonzero value selects alternate attack weights. The long store at $03:B8AB targets a different address. | `03:B6E4`, `03:B6F0`, `03:B6F2`, `03:B89F` |
| Boss direct page | +$3E | 1 | Accepted action history. Forced guard passes the same rejection test. The initial dive does not populate it. | `03:B6E9`, `03:B7C5`, `03:B8C6`, `03:B8CA` |
| WRAM | $0040 | 1 | Only the task busy byte is polled by this actor. The task poster at $00:AD2D likewise stores a byte with X in eight-bit mode. | `03:B6B6`, `03:B6BB`, `03:B6BE` |
| WRAM | $1F1F | 2 | The boss publishes its slot address from the direct-page register. | `03:B711`, `03:B712` |
| Camera state | $1E78 and $1E7E | 2 | Two independent vertical request words. Both receive the current camera Y on placement. | `03:B6FE`, `03:B701`, `03:B704` |
| Choice table | $06:D3CC | 32 | Two sixteen-byte rows indexed with the random low nibble. Normal row counts are 4 dive, 8 volley, 4 guard. Alternate counts are 3 dive, 5 volley, 8 drill. Rejection changes the distribution of accepted choices. | `03:B8B1`, `03:B8B8`, `03:B8BB`, `03:B8BF`, `03:B8C8` |
| WRAM | $00:0037 | 1 | Long-address scratch write on the alternate row. This store cannot latch the separate direct-page selector. Its reader is unconfirmed. | `03:B8AB` |
| Boss direct page | +$30 | 1 | Suppresses weapon reception on sinking calls before the last one. | `03:B9B6`, `03:B9D7` |
| Boss direct page | +$38 | 1 | Nonzero while a captured player is pinned during the ambush. The initial rise and escape paths clear it. | `03:BA49`, `03:BA90`, `03:BB20`, `03:BBDC` |
| Boss direct page | +$39 | 2 | Struggle progress is incremented as a word even though entry clears and the threshold compares only the low byte. The neighboring byte is reused by the volley. | `03:BB5A`, `03:BBAC`, `03:BBB0`, `03:BC7B` |
| Boss direct page | +$3A | 1 | Throw ordinal. Its low bit controls both the current subtype and the facing-relative muzzle offset. | `03:BC7B`, `03:BC84`, `03:BC94`, `03:BCB1` |
| WRAM | $1F53 | 1 | Wave request incremented by the body. The body waits for this byte to reach zero after sinking. | `03:B975`, `03:B9DE`, `03:B9E1` |
| WRAM | $1F54 | 1 | Capture override set on either accepted mouth test and cleared on escape, recoil or defeat. | `03:BAA5`, `03:BB35`, `03:BBE4`, `03:B8F8`, `03:B86C` |
| Player WRAM | $0A78 | 2 | Saved button edges. Mask $0300 controls facing, while any bit in $CFF0 contributes one struggle count per pass. | `03:BB93`, `03:BB96`, `03:BBA4`, `03:BBA7`, `03:BBAC` |
| Boss direct page | +$29 | 2 | Two signed byte displacements for a terrain probe. The horizontal byte is plus or minus 37 and the vertical byte is zero. | `03:BDC8`, `03:BDCE`, `03:BDD0`, `03:BDD2`, `03:BDD4` |
| Weapon pool | $10D8 + 64 * i | 1 | Active byte for nine player-weapon slots. Only a nonzero status and a zero suppression byte at +$30 permit overlap testing. | `03:BEB1`, `03:BEB6`, `03:BEBB`, `03:BEC0`, `03:BEC9`, `03:BECD` |
| WRAM | $1F56 | 1 | Saved result from the shared weapon receiver. Used as an unscaled unsigned index during digestion. | `03:BEDC`, `03:BEDF`, `03:BF19`, `03:BF1C` |
| Retaliation table | $06:D444 + weapon | 1 | The 38 bytes covered by the source receipt have nonzero entries at decimal indices 0, 1, 5, 6, 9, 11, 13, 27 and 28. The receipt length alone cannot establish the maximum weapon ID. | `03:BF19`, `03:BF1C`, `03:BF1F` |
| Absolute scratch | $0000 | 1 | Child role byte copied into projectile +$0B. Observed values are $00, $02, $04, $06, $08, $0A and $0C. | `03:B994`, `03:B9C2`, `03:BC39`, `03:BC8C`, `03:BF75`, `03:C019`, `03:C01C` |
| Absolute scratch | $0002 | 2 | Signed relative X. The helper conditionally negates this word before adding integer body X. | `03:B99C`, `03:BC9E`, `03:BF7B`, `03:C027`, `03:C02E`, `03:C033`, `03:C035` |
| Absolute scratch | $0004 | 2 | Signed Y displacement for child creation. The volley explicitly stores zero despite loading $FFFA immediately beforehand. | `03:BCA1`, `03:BCA4`, `03:C03B`, `03:C03E` |
| Absolute scratch | $0006 | 1 | Flags copied into child +$11. The lure request clears X and Y offsets but does not write this byte locally. | `03:B9A6`, `03:BC46`, `03:BCAB`, `03:C01F`, `03:C022` |
| Boss direct page | +$20 | 2 | Inherited-bank descriptor address. Paired five-byte rectangles start at $D390, $D39A, $D3A4, $D3AE, $D3B8 or $D3C2, depending on the current body or temporary mouth test. | `03:B71D`, `03:BA7C`, `03:BA88`, `03:BD65`, `03:BEAD`, `03:BEF8` |
| Boss direct page | +$3C | 2 | Current below-surface flag and previous sample at +$3D. Changes on either edge request a splash. | `03:B6DE`, `03:B6E0`, `03:C15E`, `03:C160`, `03:C162`, `03:C169`, `03:C16D` |
| Arena ring | DB:$6B00 + X | 1 | One of 128 entries. Index is ((low X >> 1) + $1F57) & $7F. The biased sample and Y compare as unsigned bytes. | `03:C18D`, `03:C197`, `03:C19A`, `03:C19E`, `03:C1A4`, `03:C1AA` |
| Wall replacements | $06:D3EC or $06:D418 | 44 | Each reviewed stage table contains eleven pairs of 16-bit map IDs. The second word applies when facing right. Selection uses a $2C-byte stage offset and four bytes per row. | `03:C0E5`, `03:C0F2`, `03:C122`, `03:C133`, `03:C140`, `03:C143` |
| Boss direct page | +$1A | 4 | Signed 8.8 horizontal and upward velocities. The common integrator adds X and subtracts Y. Recoil starts at 545 upward before gravity 64. | `03:B70D`, `03:B70F`, `03:B744`, `03:B918`, `03:B91D`, `03:B929`, `03:B92B` |
| Boss direct page | +$33 | 1 | Defeat completion latch. A set sign bit selects the stage-specific completion branch on the next poll. | `03:B863`, `03:BFB7`, `03:BFB9` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:B666` | `68 B6` | `03` | `03:B668` | `03:B662` | Role offset $00 selects the placed body. |
| `03:B66D` | `73 B6` | `03` | `03:B673` | `03:B66A` | Main state offset $00 selects admission. |
| `03:B66F` | `DD B7` | `03` | `03:B7DD` | `03:B66A` | Main state offset $02 selects combat. |
| `03:B671` | `AF BF` | `03` | `03:BFAF` | `03:B66A` | Main state offset $04 selects defeat. |
| `03:B678` | `7E B6` | `03` | `03:B67E` | `03:B675` | Admission offset $00 selects the room gate. |
| `03:B67A` | `BB B6` | `03` | `03:B6BB` | `03:B675` | Admission offset $02 selects the task wait. |
| `03:B67C` | `21 B7` | `03` | `03:B721` | `03:B675` | Admission offset $04 selects the introduction. |
| `03:B67F` | `DF E2 08` | encoded | `08:E2DF` | `03:B67E` | Stage comparison returns Z set for index twelve. |
| `03:B6B7` | `18 AD 00` | encoded | `00:AD18` | `03:B6B6` | Normal-room scheduler veneer. |
| `03:B72B` | `33 B7` | `03` | `03:B733` | `03:B723` | Introduction offset $00 selects launch. |
| `03:B72D` | `4C B7` | `03` | `03:B74C` | `03:B723` | Introduction offset $02 selects ascent. |
| `03:B72F` | `69 B7` | `03` | `03:B769` | `03:B723` | Introduction offset $04 selects descent. |
| `03:B731` | `A3 B7` | `03` | `03:B7A3` | `03:B723` | Introduction offset $06 selects health fill. |
| `03:B807` | `9A D7 08` | encoded | `08:D79A` | `03:B806` | Weapon receiver after the body action and player contact. |
| `03:B87A` | `8A B8` | `03` | `03:B88A` | `03:B7EB` | Combat offset $00 selects the decision pass. |
| `03:B87C` | `D6 B8` | `03` | `03:B8D6` | `03:B7EB` | Combat offset $02 selects recoil. |
| `03:B87E` | `5E B9` | `03` | `03:B95E` | `03:B7EB` | Combat offset $04 selects dive. |
| `03:B880` | `0C BA` | `03` | `03:BA0C` | `03:B7EB` | Combat offset $06 selects ambush. |
| `03:B882` | `2A BC` | `03` | `03:BC2A` | `03:B7EB` | Combat offset $08 selects lure. |
| `03:B884` | `59 BC` | `03` | `03:BC59` | `03:B7EB` | Combat offset $0A selects wheel volley. |
| `03:B886` | `D1 BC` | `03` | `03:BCD1` | `03:B7EB` | Combat offset $0C selects drill. |
| `03:B888` | `59 BE` | `03` | `03:BE59` | `03:B7EB` | Combat offset $0E selects guard. |
| `03:B8B5` | `42 CB 08` | encoded | `08:CB42` | `03:B8B4` | Random source used on every table draw. |
| `03:B8DB` | `E1 B8` | `03` | `03:B8E1` | `03:B8D8` | Recoil offset $00 selects release and launch. |
| `03:B8DD` | `27 B9` | `03` | `03:B927` | `03:B8D8` | Recoil offset $02 selects gravity and contact. |
| `03:B8DF` | `50 B9` | `03` | `03:B950` | `03:B8D8` | Recoil offset $04 selects recovery. |
| `03:B930` | `B8 C0` | `03` | `03:C0B8` | `03:B92F` | Supplement ordinary terrain with the arena floor threshold. |
| `03:B963` | `6B B9` | `03` | `03:B96B` | `03:B960` | Dive offset $00 selects the wave request. |
| `03:B965` | `7B B9` | `03` | `03:B97B` | `03:B960` | Dive offset $02 selects the windup. |
| `03:B967` | `B4 B9` | `03` | `03:B9B4` | `03:B960` | Dive offset $04 selects sinking. |
| `03:B969` | `DE B9` | `03` | `03:B9DE` | `03:B960` | Dive offset $06 selects the wave wait. |
| `03:BA11` | `1F BA` | `03` | `03:BA1F` | `03:BA0E` | Ambush offset $00 selects launch. |
| `03:BA13` | `4B BA` | `03` | `03:BA4B` | `03:BA0E` | Ambush offset $02 selects ascent. |
| `03:BA15` | `B6 BA` | `03` | `03:BAB6` | `03:BA0E` | Ambush offset $04 selects descent. |
| `03:BA17` | `43 BB` | `03` | `03:BB43` | `03:BA0E` | Ambush offset $06 selects pull-down. |
| `03:BA19` | `67 BB` | `03` | `03:BB67` | `03:BA0E` | Ambush offset $08 selects the bite loop. |
| `03:BA1B` | `C5 BB` | `03` | `03:BBC5` | `03:BA0E` | Ambush offset $0A selects escape. |
| `03:BA1D` | `EB BB` | `03` | `03:BBEB` | `03:BA0E` | Ambush offset $0C selects retry. |
| `03:BA82` | `65 D8 08` | encoded | `08:D865` | `03:BA81` | Temporary mouth overlap during ascent with a 16-bit player address. |
| `03:BB12` | `65 D8 08` | encoded | `08:D865` | `03:BB11` | Falling mouth check, skipped on landing. |
| `03:BC2F` | `33 BC` | `03` | `03:BC33` | `03:BC2C` | Lure offset $00 selects the child request. |
| `03:BC31` | `4E BC` | `03` | `03:BC4E` | `03:BC2C` | Lure offset $02 selects the delay. |
| `03:BC47` | `08 C0` | `03` | `03:C008` | `03:BC46` | Lure request with two zero offsets. |
| `03:BC5E` | `64 BC` | `03` | `03:BC64` | `03:BC5B` | Volley offset $00 selects setup. |
| `03:BC60` | `7D BC` | `03` | `03:BC7D` | `03:BC5B` | Volley offset $02 selects the throw marker. |
| `03:BC62` | `C5 BC` | `03` | `03:BCC5` | `03:BC5B` | Volley offset $04 selects recovery. |
| `03:BCAF` | `08 C0` | `03` | `03:C008` | `03:BCAE` | Alternating wheel launch request. |
| `03:BCD6` | `E8 BC` | `03` | `03:BCE8` | `03:BCD3` | Drill offset $00 selects setup. |
| `03:BCD8` | `30 BD` | `03` | `03:BD30` | `03:BCD3` | Drill offset $02 selects ascent. |
| `03:BCDA` | `48 BD` | `03` | `03:BD48` | `03:BCD3` | Drill offset $04 selects alignment. |
| `03:BCDC` | `73 BD` | `03` | `03:BD73` | `03:BCD3` | Drill offset $06 selects windup. |
| `03:BCDE` | `B7 BD` | `03` | `03:BDB7` | `03:BCD3` | Drill offset $08 selects charge. |
| `03:BCE0` | `FD BD` | `03` | `03:BDFD` | `03:BCD3` | Drill offset $0A selects grinding. |
| `03:BCE2` | `25 BE` | `03` | `03:BE25` | `03:BCD3` | Drill offset $0C selects drop setup. |
| `03:BCE4` | `32 BE` | `03` | `03:BE32` | `03:BCD3` | Drill offset $0E selects the falling test. |
| `03:BCE6` | `4D BE` | `03` | `03:BE4D` | `03:BCD3` | Drill offset $10 selects recovery. |
| `03:BE06` | `E1 C0` | `03` | `03:C0E1` | `03:BE05` | Wall edit after a full grind. |
| `03:BE16` | `43 C0` | `03` | `03:C043` | `03:BE15` | Attempt a separate debris effect. |
| `03:BE5E` | `6C BE` | `03` | `03:BE6C` | `03:BE5B` | Guard offset $00 selects opening. |
| `03:BE60` | `79 BE` | `03` | `03:BE79` | `03:BE5B` | Guard offset $02 selects windup. |
| `03:BE62` | `8C BE` | `03` | `03:BE8C` | `03:BE5B` | Guard offset $04 selects interception. |
| `03:BE64` | `F3 BE` | `03` | `03:BEF3` | `03:BE5B` | Guard offset $06 selects swallowing. |
| `03:BE66` | `15 BF` | `03` | `03:BF15` | `03:BE5B` | Guard offset $08 selects digestion. |
| `03:BE68` | `46 BF` | `03` | `03:BF46` | `03:BE5B` | Guard offset $0A selects counter. |
| `03:BE6A` | `98 BF` | `03` | `03:BF98` | `03:BE5B` | Guard offset $0C selects closure. |
| `03:BEC1` | `65 D8 08` | encoded | `08:D865` | `03:BEC0` | Mouth overlap against one eligible player projectile. |
| `03:BED9` | `9A D7 08` | encoded | `08:D79A` | `03:BED8` | The receiver resolves the weapon before $1F2F is read. |
| `03:BF89` | `08 C0` | `03` | `03:C008` | `03:BF88` | Counter projectile request. |
| `03:BFBF` | `CB BF 2A` | encoded | `2A:BFCB` | `03:BFBE` | Long call to the separate shared defeat controller. |
| `03:BFDA` | `F1 E2 08` | encoded | `08:E2F1` | `03:BFD9` | Stage twelve completion service. |
| `03:C00C` | `1C DB 00` | encoded | `00:DB1C` | `03:C00B` | Allocate a hostile projectile from the shared eight-slot pool. |
| `03:C047` | `97 DA 00` | encoded | `00:DA97` | `03:C046` | Allocate debris from the forty-slot effect pool. |
| `03:C068` | `42 CB 08` | encoded | `08:CB42` | `03:C067` | First random accumulator word after debris reservation. |
| `03:C08C` | `42 CB 08` | encoded | `08:CB42` | `03:C08B` | Second random accumulator word for vertical speed. |
| `03:C0B9` | `5E CD 08` | encoded | `08:CD5E` | `03:C0B8` | Terrain service before the synthetic floor test. |
| `03:C108` | `28 CC 08` | encoded | `08:CC28` | `03:C107` | World map lookup entered with direct page zero. |
| `03:C148` | `9A B6 00` | encoded | `00:B69A` | `03:C147` | Request a graphics update after committing the map. |
| `03:C165` | `8D C1` | `03` | `03:C18D` | `03:C164` | Byte-indexed arena ring comparison. |
| `03:C1C8` | `73 C6 08` | encoded | `08:C673` | `03:C1C7` | Script advance wrapper used by multiple phases. |
| `80:FC06` | `86 FD` | `80` | `80:FD86` | `80:D225` | Type 3 ID $3C. The mirrored bank $80 table uses two-byte program-bank targets. |
| `80:FD87` | `5D B6 03` | encoded | `03:B65D` | `80:FD86` | Long operand of the assigned enemy bridge. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:B65D

Select the body by parameter.

```asm
; Source    M   X   Instruction       Interpretation
03:B65D   8   8   LDA $0B
03:B65F   8   8   AND #$7F          ; Discard bit 7. The low seven bits are already a byte offset, with no doubling or bounds check.
03:B661   8   8   TAX
03:B662   8   8   JSR ($B666,X)     ; Both placed records use zero. Only one word precedes the next routine.
03:B665   8   8   RTL               ; Return across banks after the selected routine finishes.
```

### 03:B668

Dispatch the main state.

```asm
; Source    M   X   Instruction       Interpretation
03:B668   8   8   LDX $01           ; The main state is an even byte offset.
03:B66A   8   8   JMP ($B66D,X)     ; Use three program-bank words beginning at $B66D.
```

### 03:B673

Dispatch admission by +$02.

```asm
; Source    M   X   Instruction       Interpretation
03:B673   8   8   LDX $02
03:B675   8   8   JMP ($B678,X)     ; Select the entry gate, room wait or introduction.
```

### 03:B67E

Distinguish the rematch from the normal room.

```asm
; Source    M   X   Instruction       Interpretation
03:B67E   8   8   JSL $08E2DF       ; $08:E2DF compares stage $1FAD with $0C in byte mode.
03:B682   8   8   BEQ $03:B691      ; The rematch skips both normal-room tests.
03:B684   8   8   BIT $1F62
03:B687   8   8   BPL $03:B6BA      ; Wait while bit 7 of $1F62 is clear.
03:B689   8   8   BIT $1FC1
03:B68C   8   8   BVC $03:B691      ; Execute admission if bit 6 of $1FC1 is clear.
03:B68E   8   8   JMP $BFC3         ; A completed normal stage goes directly to the victory branch.
```

### 03:B691

Start the hold and choose whether to post the room task.

```asm
; Source    M   X   Instruction       Interpretation
03:B691   8   8   JSL $08DCDD       ; Request the shared player hold.
03:B695   8   8   LDA #$5C
03:B697   8   8   JSL $00849D       ; Issue the room command.
03:B69B   8   8   LDA $001F39
03:B69F   8   8   BEQ $03:B6A7      ; Skip the additional request if the control byte at $00:1F39 is zero.
03:B6A1   8   8   LDA #$27
03:B6A3   8   8   JSL $008457
03:B6A7   8   8   LDA #$02
03:B6A9   8   8   STA $02           ; The next state polls readiness.
03:B6AB   8   8   JSL $08E2DF       ; Compare stage again after the service calls.
03:B6AF   8   8   BEQ $03:B6BA      ; Stage $0C bypasses task posting but still advances to the wait state.
03:B6B1   8   8   LDA #$01
03:B6B3   8   8   STA $1F18         ; Set the normal room request byte.
03:B6B6   8   8   JSL $00AD18       ; Post the task. $00:AD2D stores the busy value with byte X.
03:B6BA   8   8   RTS
```

### 03:B6BB

Wait for the low busy byte and reset encounter fields.

```asm
; Source    M   X   Instruction       Interpretation
03:B6BB   8   8   LDA $0040         ; Byte A reads only $0040. The adjacent byte does not participate in this branch.
03:B6BE   8   8   BNE $03:B6BA      ; Any nonzero value returns through $B6BA.
03:B6C0   8   8   JSL $00DA22       ; Apply type 3 defaults. $00:DA4E returns with byte A.
03:B6C4   8   8   STZ $01           ; Replace the default main state with admission state zero.
03:B6C6   8   8   LDA #$04
03:B6C8   8   8   STA $02           ; Set the next admission offset to four.
03:B6CA   8   8   STZ $03
03:B6CC   8   8   LDA $11
03:B6CE   8   8   AND #$0E
03:B6D0   8   8   STA $36           ; Preserve attribute bits 1 through 3.
03:B6D2   8   8   LDA #$03
03:B6D4   8   8   STA $26           ; Set contact damage to three.
03:B6D6   8   8   STZ $27           ; Health starts at zero.
03:B6D8   8   8   STZ $35           ; Clear the hit timer.
03:B6DA   8   8   LDA #$02
03:B6DC   8   8   STA $12
03:B6DE   8   8   STZ $3C           ; Clear the surface sample pair.
03:B6E0   8   8   STZ $3D
03:B6E2   8   8   STZ $30           ; Clear the weapon-scan suppression byte.
03:B6E4   8   8   STZ $37           ; Clear the alternate-action selector.
03:B6E6   8   8   STZ $1F55         ; Reset the shared drill gate.
03:B6E9   8   8   STZ $3E           ; Forget the previous chosen action.
03:B6EB   8   8   LDA #$08
03:B6ED   8   8   CMP $1FAD
03:B6F0   8   8   BEQ $03:B6F4      ; Stage eight keeps the selector zero.
03:B6F2   8   8   STA $37           ; Every other stage stores eight, including the rematch.
```

### 03:B6F4

Set the whole-pixel position and enter the first motion update.

```asm
; Source    M   X   Instruction       Interpretation
03:B6F4   8   8   REP #$21          ; Use word A and clear carry before adding.
03:B6F6  16   8   LDA $1E5D
03:B6F9  16   8   ADC #$00B8
03:B6FC  16   8   STA $05           ; Set integer X to the current camera left plus 184.
03:B6FE  16   8   LDA $1E60
03:B701  16   8   STA $1E78         ; Copy the current camera top to the minimum Y request.
03:B704  16   8   STA $1E7E         ; Set the maximum Y request to the same word.
03:B707  16   8   CLC
03:B708  16   8   ADC #$00F0
03:B70B  16   8   STA $08           ; Set integer Y to the camera top plus 240. Neither fractional byte is written.
03:B70D  16   8   STZ $1A           ; Clear horizontal speed.
03:B70F  16   8   STZ $1C           ; Clear upward speed.
03:B711  16   8   TDC
03:B712  16   8   STA $1F1F         ; Publish the direct-page address of this boss slot.
03:B715  16   8   LDA #$A664
03:B718  16   8   STA $31           ; Install the local word $A664. Its downstream meaning is outside this review.
03:B71A  16   8   LDA #$D390
03:B71D  16   8   STA $20           ; Select the normal descriptor pair at DB:$D390.
03:B71F  16   8   SEP #$20          ; Restore byte A and fall straight into the intro dispatch.
```

### 03:B721

Dispatch introduction by +$03.

```asm
; Source    M   X   Instruction       Interpretation
03:B721   8   8   LDX $03
03:B723   8   8   JSR ($B72B,X)     ; Call the selected stage of the introduction.
03:B726   8   8   JSL $00D859       ; Refresh presentation after the subroutine returns.
03:B72A   8   8   RTS
```

### 03:B733

Arm a launch with no idle interval.

```asm
; Source    M   X   Instruction       Interpretation
03:B733   8   8   LDA #$02
03:B735   8   8   STA $03           ; Select ascent.
03:B737   8   8   LDA #$05
03:B739   8   8   JSL $08C690       ; Initialize selector five.
03:B73D   8   8   REP #$20
03:B73F  16   8   STZ $1A           ; No horizontal displacement.
03:B741  16   8   LDA #$0800
03:B744  16   8   STA $1C           ; Set upward speed to 2048 subpixels per dispatch.
03:B746  16   8   SEP #$20
03:B748   8   8   LDA #$40
03:B74A   8   8   STA $1E           ; Store gravity 64 and enter the first motion call immediately.
```

### 03:B74C

Rise through the zero-speed step.

```asm
; Source    M   X   Instruction       Interpretation
03:B74C   8   8   JSL $00D98D       ; Subtract the low gravity byte before integrating. $00:D98D preserves the caller status.
03:B750   8   8   REP #$20
03:B752  16   8   LDA $1C           ; Test the full signed speed.
03:B754  16   8   SEP #$20
03:B756   8   8   BPL $03:B762      ; Zero remains in ascent. The first negative result occurs on movement call 33.
03:B758   8   8   LDA #$04
03:B75A   8   8   STA $03           ; Select descent.
03:B75C   8   8   LDA #$07
03:B75E   8   8   JSL $08C690       ; Change selector at the sign transition.
03:B762   8   8   JSR $C15E         ; Check surface crossing before advancing.
03:B765   8   8   JSR $C1C7         ; Advance the current script.
03:B768   8   8   RTS
```

### 03:B769

Land, request a splash and begin the fill delay.

```asm
; Source    M   X   Instruction       Interpretation
03:B769   8   8   JSL $00D98D       ; Integrate with gravity first.
03:B76D   8   8   JSR $C0B8         ; Combine the terrain result with the camera-relative lower limit.
03:B770   8   8   LDA $2B
03:B772   8   8   AND #$04
03:B774   8   8   BEQ $03:B79F      ; Continue falling while bit 2 is clear.
03:B776   8   8   LDA #$14
03:B778   8   8   JSL $00851E
03:B77C   8   8   STZ $0000         ; Request child subtype zero.
03:B77F   8   8   REP #$20
03:B781  16   8   STZ $0002         ; Clear the X and Y offsets as words.
03:B784  16   8   STZ $0004
03:B787  16   8   SEP #$20
03:B789   8   8   LDA $11
03:B78B   8   8   STA $0006         ; Publish the current attributes.
03:B78E   8   8   JSR $C008         ; Attempt one child allocation without branching on failure.
03:B791   8   8   LDA #$06
03:B793   8   8   STA $03           ; Select fill.
03:B795   8   8   LDA #$09
03:B797   8   8   JSL $08C690       ; Install selector nine.
03:B79B   8   8   LDA #$3C
03:B79D   8   8   STA $34           ; Store a 60-dispatch initial timer.
03:B79F   8   8   JSR $C1C7         ; Advance on landing or continued descent.
03:B7A2   8   8   RTS
```

### 03:B7A3

Fill one health unit on every expiration.

```asm
; Source    M   X   Instruction       Interpretation
03:B7A3   8   8   DEC $34           ; Decrement the byte timer before checking it.
03:B7A5   8   8   BNE $03:B7D9      ; Nonzero counts still advance the script at $B7D9.
03:B7A7   8   8   LDA #$02
03:B7A9   8   8   STA $34           ; Subsequent expirations are two calls apart.
03:B7AB   8   8   LDA $27
03:B7AD   8   8   AND #$7F          ; Ignore bit 7 for the comparison.
03:B7AF   8   8   CMP #$20
03:B7B1   8   8   BEQ $03:B7BF      ; Check for 32 before incrementing.
03:B7B3   8   8   INC A
03:B7B4   8   8   ORA #$80
03:B7B6   8   8   STA $27           ; Write the incremented health with its high bit set.
03:B7B8   8   8   LDA #$15
03:B7BA   8   8   JSL $00851E
03:B7BE   8   8   RTS               ; Filling skips the script advance on this branch.
```

### 03:B7BF

Start combat two calls after the final point.

```asm
; Source    M   X   Instruction       Interpretation
03:B7BF   8   8   LDA #$02
03:B7C1   8   8   STA $01           ; Select main state two. Counting from the first fill dispatch, release happens at call 124 after the 32nd increase on call 122.
03:B7C3   8   8   LDA #$04
03:B7C5   8   8   STA $02           ; Start with dive directly. Choice history at +$3E is still zero.
03:B7C7   8   8   STZ $03           ; Clear the nested phase.
03:B7C9   8   8   JSL $08DD02       ; Release the player.
03:B7CD   8   8   LDA $001F39
03:B7D1   8   8   BEQ $03:B7D9      ; The control byte gates another system request.
03:B7D3   8   8   LDA #$1A
03:B7D5   8   8   JSL $008457
03:B7D9   8   8   JSR $C1C7         ; Advance the script on this pass.
03:B7DC   8   8   RTS
```

### 03:B7DD

Run the selected action before both contact services.

```asm
; Source    M   X   Instruction       Interpretation
03:B7DD   8   8   JSL $08E2E5       ; The player-health gate at $08:E2E5 can set +$30 to suppress weapon checks.
03:B7E1   8   8   LDA $11
03:B7E3   8   8   AND #$F1
03:B7E5   8   8   ORA $36
03:B7E7   8   8   STA $11           ; Restore attribute bits from +$36.
03:B7E9   8   8   LDX $02
03:B7EB   8   8   JSR ($B87A,X)     ; Dispatch by the byte at +$02.
03:B7EE   8   8   JSL $08D752       ; Resolve player contact after the action may have changed shape, position or facing.
03:B7F2   8   8   LDA $02           ; Read the action again after the call.
03:B7F4   8   8   CMP #$0E
03:B7F6   8   8   BEQ $03:B7FC      ; A remaining guard action takes row $10.
03:B7F8   8   8   LDA #$0F
03:B7FA   8   8   BRA $03:B7FE      ; Other actions use row $0F before the timer override.
```

### 03:B7FC

Resolve the weapon row and classify a hit.

```asm
; Source    M   X   Instruction       Interpretation
03:B7FC   8   8   LDA #$10          ; Guard uses row $10.
03:B7FE   8   8   LDX $35
03:B800   8   8   BEQ $03:B804      ; Zero hit timer retains the action-specific row.
03:B802   8   8   LDA #$05          ; An active timer overrides either row with five.
03:B804   8   8   STA $28           ; Publish the receiver selector.
03:B806   8   8   JSL $08D79A       ; The shared weapon service restores byte widths at $08:D7D0 or $08:DB70.
03:B80A   8   8   BEQ $03:B836      ; No reported hit goes to the ordinary tail.
03:B80C   8   8   LDA #$21
03:B80E   8   8   JSL $00851E
03:B812   8   8   LDA $27
03:B814   8   8   AND #$7F
03:B816   8   8   BEQ $03:B83E      ; Zero remaining health takes the lethal path.
03:B818   8   8   LDA #$3C
03:B81A   8   8   STA $35           ; Set the hit timer to 60 for every surviving hit.
03:B81C   8   8   LDA $1F2F         ; Inspect the weapon ID already selected by the receiver.
03:B81F   8   8   CMP #$0C
03:B821   8   8   BEQ $03:B827      ; ID $0C forces recoil.
03:B823   8   8   CMP #$15
03:B825   8   8   BNE $03:B836      ; Only $15 joins it from the second test.
```

### 03:B827

Redirect to recoil or finish a live combat update.

```asm
; Source    M   X   Instruction       Interpretation
03:B827   8   8   LDA #$40
03:B829   8   8   TRB $11           ; Clear facing bit 6.
03:B82B   8   8   LDA $1F2D
03:B82E   8   8   TSB $11           ; Merge the receiver direction.
03:B830   8   8   LDA #$02
03:B832   8   8   STA $02           ; Select recoil for the following action dispatch.
03:B834   8   8   STZ $03           ; Reset its phase.
03:B836   8   8   JSR $BFE4         ; A surviving hit's new timer drops from 60 to 59 on this same call.
03:B839   8   8   JSL $00D859       ; Refresh presentation after the hit pass.
03:B83D   8   8   RTS
```

### 03:B83E

Enter defeat and release capture state.

```asm
; Source    M   X   Instruction       Interpretation
03:B83E   8   8   LDA #$40
03:B840   8   8   TRB $11           ; Use the incoming direction for the defeat pose.
03:B842   8   8   LDA $1F2D
03:B845   8   8   TSB $11
03:B847   8   8   LDA #$04
03:B849   8   8   STA $01           ; Select main state four.
03:B84B   8   8   STZ $02           ; Clear action and phase for the common sequence.
03:B84D   8   8   STZ $03
03:B84F   8   8   LDA $36
03:B851   8   8   AND #$FD
03:B853   8   8   STA $36           ; Clear the alternating attribute bit in the saved mask.
03:B855   8   8   JSR $C1AE         ; Restore the normal assembly if the drill was active.
03:B858   8   8   LDA #$01
03:B85A   8   8   STA $1F1D         ; Set both defeat-related global flags.
03:B85D   8   8   STA $1F2C
03:B860   8   8   STZ $1EAA         ; Clear the encounter word's low byte at $1EAA.
03:B863   8   8   STZ $33           ; Clear the completion flag.
03:B865   8   8   JSR $C1CC         ; Call the release helper if the player still has health.
03:B868   8   8   JSL $08DCDD       ; Request the shared hold.
03:B86C   8   8   STZ $1F54         ; Clear the capture override.
03:B86F   8   8   LDA #$0A
03:B871   8   8   JSL $08C690       ; Select the defeat pose.
03:B875   8   8   JSL $00D859       ; Refresh presentation and return without the hit-flash tail.
03:B879   8   8   RTS
```

### 03:B88A

Try a forced guard before drawing.

```asm
; Source    M   X   Instruction       Interpretation
03:B88A   8   8   LDA #$03
03:B88C   8   8   STA $26           ; Restore contact damage three.
03:B88E   8   8   LDA $0A0D
03:B891   8   8   BEQ $03:B89C      ; A zero player shot counter selects the random path.
03:B893   8   8   LDA $0A07
03:B896   8   8   BNE $03:B89C      ; A nonzero movement byte also selects the random path.
03:B898   8   8   LDA #$0E
03:B89A   8   8   BRA $03:B8C2      ; Offer guard directly, still subject to the last-choice check.
```

### 03:B89C

Select a probability row and reject the previous action.

```asm
; Source    M   X   Instruction       Interpretation
03:B89C   8   8   STZ $0000         ; Reset the table byte offset for each attempt.
03:B89F   8   8   LDA $37
03:B8A1   8   8   BNE $03:B8AB      ; Nonzero slot +$37 selects the second half unconditionally.
03:B8A3   8   8   LDA $27
03:B8A5   8   8   AND #$7F          ; Strip the health flag before comparing with 16.
03:B8A7   8   8   CMP #$10
03:B8A9   8   8   BPL $03:B8B4      ; Health 16 through 127 uses the first half in stage eight.
03:B8AB   8   8   STA $000037       ; The long store targets $00:0037, not direct-page +$37. It writes the selector or the low health value.
03:B8AF   8   8   LDA #$10
03:B8B1   8   8   STA $0000         ; Set table offset 16.
03:B8B4   8   8   JSL $08CB42       ; Consume a fresh random byte, including after rejection.
03:B8B8   8   8   AND #$0F
03:B8BA   8   8   CLC
03:B8BB   8   8   ADC $0000
03:B8BE   8   8   TAX
03:B8BF   8   8   LDA $D3CC,X       ; Use a byte from DB:$D3CC indexed by the low nibble plus zero or 16.
03:B8C2   8   8   STA $02           ; Temporarily write the candidate action.
03:B8C4   8   8   STZ $03
03:B8C6   8   8   CMP $3E
03:B8C8   8   8   BEQ $03:B89C      ; A repeat restarts at $B89C, bypassing the forced guard test.
03:B8CA   8   8   STA $3E           ; Remember only the accepted choice.
03:B8CC   8   8   REP #$20
03:B8CE  16   8   LDA #$D390
03:B8D1  16   8   STA $20           ; Reset the descriptor to the normal pair.
03:B8D3  16   8   SEP #$20
03:B8D5   8   8   RTS
```

### 03:B8D6

Dispatch recoil by phase.

```asm
; Source    M   X   Instruction       Interpretation
03:B8D6   8   8   LDX $03
03:B8D8   8   8   JMP ($B8DB,X)     ; Use three adjacent words with even byte offsets.
```

### 03:B8E1

Break the capture and launch away from the player.

```asm
; Source    M   X   Instruction       Interpretation
03:B8E1   8   8   LDA #$03
03:B8E3   8   8   STA $26           ; Set damage to three.
03:B8E5   8   8   LDA $36
03:B8E7   8   8   AND #$FD
03:B8E9   8   8   STA $36           ; Drop the guard alternation bit.
03:B8EB   8   8   LDA #$02
03:B8ED   8   8   STA $03           ; Select the motion phase.
03:B8EF   8   8   JSR $C1AE         ; Restore the normal assembly.
03:B8F2   8   8   STZ $0A3C         ; Clear the player capture byte.
03:B8F5   8   8   JSR $C1CC         ; Release a living player.
03:B8F8   8   8   STZ $1F54         ; Clear the arena override.
03:B8FB   8   8   REP #$20
03:B8FD  16   8   LDA #$0040
03:B900  16   8   TRB $11           ; Clear facing bit 6 in a word spanning +$11 and +$12.
03:B902  16   8   LDA $05
03:B904  16   8   CMP $09DD
03:B907  16   8   BPL $03:B90E      ; For ordinary room coordinates, X at or beyond the player stays left-facing.
03:B909  16   8   LDA #$0040
03:B90C  16   8   TSB $11           ; Otherwise face right.
03:B90E  16   8   LDA #$0100
03:B911  16   8   BIT $10
03:B913  16   8   BVC $03:B918      ; Word BIT at +$10 reads V from bit 6 of +$11.
03:B915  16   8   LDA #$FF00
03:B918  16   8   STA $1A           ; Move horizontally by one pixel away from the player.
03:B91A  16   8   LDA #$0221
03:B91D  16   8   STA $1C           ; Store upward speed 545 before this pass's gravity step.
03:B91F  16   8   SEP #$20
03:B921   8   8   LDA #$0A
03:B923   8   8   JSL $08C690       ; Select script ten and fall into the first recoil motion.
```

### 03:B927

Test floor before side contact in recoil.

```asm
; Source    M   X   Instruction       Interpretation
03:B927   8   8   LDA #$40
03:B929   8   8   STA $1E           ; Gravity is 64, giving a first upward step of 481 subpixels.
03:B92B   8   8   JSL $00D98D       ; Move before the floor comparison.
03:B92F   8   8   JSR $C0B8         ; Supplement terrain with the camera-relative test.
03:B932   8   8   LDA $2B
03:B934   8   8   AND #$04
03:B936   8   8   BEQ $03:B942      ; No floor contact permits checking the sides.
03:B938   8   8   STZ $1C           ; Clear both vertical speed bytes on landing.
03:B93A   8   8   STZ $1D
03:B93C   8   8   LDA #$04
03:B93E   8   8   STA $03           ; Select recovery.
03:B940   8   8   BRA $03:B94C      ; Bypass the horizontal stop when landing wins.
```

### 03:B942

Stop on a side report if still airborne.

```asm
; Source    M   X   Instruction       Interpretation
03:B942   8   8   LDA $2B
03:B944   8   8   AND #$03          ; Test both side bits.
03:B946   8   8   BEQ $03:B94C      ; Without side contact preserve the step.
03:B948   8   8   STZ $1A           ; Clear both horizontal speed bytes.
03:B94A   8   8   STZ $1B
03:B94C   8   8   JSR $C1C7         ; Advance once after either branch.
03:B94F   8   8   RTS
```

### 03:B950

Return to a dive after recovery.

```asm
; Source    M   X   Instruction       Interpretation
03:B950   8   8   LDA $0F
03:B952   8   8   BPL $03:B95A      ; Wait for the end flag.
03:B954   8   8   LDA #$04
03:B956   8   8   STA $02           ; Choose dive without updating the previous random choice.
03:B958   8   8   STZ $03           ; Reset phase.
03:B95A   8   8   JSR $C1C7         ; Advance even on the transition.
03:B95D   8   8   RTS
```

### 03:B95E

Dispatch the dive.

```asm
; Source    M   X   Instruction       Interpretation
03:B95E   8   8   LDX $03
03:B960   8   8   JMP ($B963,X)     ; Four phase words control wave initiation, windup, sinking and acknowledgment.
```

### 03:B96B

Start the wave and wait for selector four to end.

```asm
; Source    M   X   Instruction       Interpretation
03:B96B   8   8   LDA #$02
03:B96D   8   8   STA $03           ; Set the next phase and continue into its test.
03:B96F   8   8   LDA #$04
03:B971   8   8   JSL $08C690       ; Install selector four.
03:B975   8   8   INC $1F53         ; Increment the shared request byte for the separate arena controller.
03:B978   8   8   JSR $C0D0         ; Reevaluate facing.
03:B97B   8   8   BIT $0F
03:B97D   8   8   BPL $03:B9B0      ; Bit 7 clear leaves the current program running.
03:B97F   8   8   LDA #$04
03:B981   8   8   STA $03           ; Select the sink.
03:B983   8   8   REP #$20
03:B985  16   8   STZ $1A           ; Clear horizontal speed.
03:B987  16   8   LDA #$FEC0
03:B98A  16   8   STA $1C           ; Upward velocity $FEC0 moves down 320 subpixels per call.
03:B98C  16   8   SEP #$20
03:B98E   8   8   LDA #$14
03:B990   8   8   JSL $00851E
03:B994   8   8   STZ $0000         ; Select child subtype zero.
03:B997   8   8   REP #$20
03:B999  16   8   LDA #$FFF0
03:B99C  16   8   STA $0002         ; Use a facing-relative X offset of minus 16 and clear the Y offset.
03:B99F  16   8   STZ $0004
03:B9A2  16   8   SEP #$20
03:B9A4   8   8   LDA $11
03:B9A6   8   8   STA $0006
03:B9A9   8   8   JSR $C008         ; Attempt one splash.
03:B9AC   8   8   LDA #$E0
03:B9AE   8   8   STA $34           ; Initialize the sink timer to 224.
03:B9B0   8   8   JSR $C1C7         ; Advance the script on either path.
03:B9B3   8   8   RTS
```

### 03:B9B4

Sink for a fixed number of movement calls.

```asm
; Source    M   X   Instruction       Interpretation
03:B9B4   8   8   LDA #$01
03:B9B6   8   8   STA $30           ; Set the byte which suppresses weapon scanning.
03:B9B8   8   8   JSL $00D9AF       ; Integrate with no gravity change.
03:B9BC   8   8   DEC $34           ; Test the timer only after moving.
03:B9BE   8   8   BNE $03:B9DD      ; While nonzero, retain suppression.
03:B9C0   8   8   LDA #$0C
03:B9C2   8   8   STA $0000         ; Request subtype $0C at the current position.
03:B9C5   8   8   REP #$20
03:B9C7  16   8   STZ $0002
03:B9CA  16   8   STZ $0004
03:B9CD  16   8   SEP #$20
03:B9CF   8   8   LDA $11
03:B9D1   8   8   STA $0006
03:B9D4   8   8   JSR $C008         ; Failure does not stop the next transition.
03:B9D7   8   8   STZ $30           ; Clear suppression before the ordinary post-action hit pass on the final call.
03:B9D9   8   8   LDA #$06
03:B9DB   8   8   STA $03           ; Select the shared-wave wait.
03:B9DD   8   8   RTS
```

### 03:B9DE

Choose a lure only after wave completion.

```asm
; Source    M   X   Instruction       Interpretation
03:B9DE   8   8   LDA $1F53
03:B9E1   8   8   BNE $03:BA0B      ; Return until the separate arena service clears $1F53. In the CP3 run with no shoulder input, the arena ahead of the body clears its request on t1132. The body branches on that same pass.
03:B9E3   8   8   REP #$20
03:B9E5  16   8   LDA $1E60
03:B9E8  16   8   CLC
03:B9E9  16   8   ADC #$00A0        ; Calculate camera Y plus 160.
03:B9EC  16   8   CMP $09E0
03:B9EF  16   8   BMI $03:BA03      ; Player Y greater than this threshold selects ambush directly. Equality reaches the flag test.
03:B9F1  16   8   LDA $0A03
03:B9F4  16   8   AND #$0003        ; Inspect the low two bits of the player word.
03:B9F7  16   8   BEQ $03:BA03      ; Both clear bypass the lure. The two tested outcomes at X=3862 are Y=1410 and bits 2 selecting the lure, or Y=1469 with bits clear selecting the ambush.
03:B9F9  16   8   SEP #$20
03:B9FB   8   8   LDA #$08
03:B9FD   8   8   STA $02           ; Select action eight and reset its phase.
03:B9FF   8   8   STZ $03
03:BA01   8   8   BRA $03:BA0B      ; Return in byte mode.
```

### 03:BA03

Proceed directly to ambush.

```asm
; Source    M   X   Instruction       Interpretation
03:BA03  16   8   SEP #$20          ; Both incoming comparisons used word A. Restore byte mode.
03:BA05   8   8   LDA #$06
03:BA07   8   8   STA $02           ; Select action six.
03:BA09   8   8   STZ $03           ; Clear the phase.
03:BA0B   8   8   RTS               ; The earlier wait path also returns here in byte mode.
```

### 03:BA0C

Dispatch the ambush and escape phases.

```asm
; Source    M   X   Instruction       Interpretation
03:BA0C   8   8   LDX $03
03:BA0E   8   8   JMP ($BA11,X)     ; Seven nested words are addressed by the phase byte.
```

### 03:BA1F

Launch under the player and enter the rising movement immediately.

```asm
; Source    M   X   Instruction       Interpretation
03:BA1F   8   8   LDA #$02
03:BA21   8   8   STA $03           ; Select ascent.
03:BA23   8   8   LDA #$05
03:BA25   8   8   JSL $08C690
03:BA29   8   8   STZ $26           ; Disable ordinary contact damage.
03:BA2B   8   8   REP #$20
03:BA2D  16   8   LDA $09DD
03:BA30  16   8   STA $05           ; Copy the player's whole X.
03:BA32  16   8   LDA $1E60
03:BA35  16   8   CLC
03:BA36  16   8   ADC #$0100        ; Place the boss 256 pixels below the current camera top.
03:BA39  16   8   STA $08
03:BA3B  16   8   STZ $1A           ; Clear horizontal speed.
03:BA3D  16   8   LDA #$0800
03:BA40  16   8   STA $1C           ; Set upward speed 2048.
03:BA42  16   8   LDA #$D3A4
03:BA45  16   8   STA $20           ; Use the jump descriptor.
03:BA47  16   8   SEP #$20
03:BA49   8   8   STZ $38           ; Clear the capture flag.
03:BA4B   8   8   JSL $00D98D       ; Apply the first gravity step on this same call.
03:BA4F   8   8   REP #$20
03:BA51  16   8   LDA $1C
03:BA53  16   8   SEP #$20
03:BA55   8   8   BPL $03:BA67      ; Nonnegative speed permits a mouth test.
03:BA57   8   8   LDA #$04
03:BA59   8   8   STA $03           ; Negative speed selects descent.
03:BA5B   8   8   LDA $38
03:BA5D   8   8   BNE $03:BA67      ; A current captive bypasses the selector change.
03:BA5F   8   8   LDA #$07
03:BA61   8   8   JSL $08C690       ; Change selector on an uncaptured turn.
03:BA65   8   8   BRA $03:BAA8      ; Skip the mouth test on this turn.
```

### 03:BA67

Test the temporary mouth rectangle during ascent.

```asm
; Source    M   X   Instruction       Interpretation
03:BA67   8   8   LDA $38
03:BA69   8   8   BNE $03:BAA8      ; An existing captive goes to the pinning check.
03:BA6B   8   8   LDA $0A62
03:BA6E   8   8   BNE $03:BAAF      ; Skip capture when $0A62 is nonzero.
03:BA70   8   8   LDA $09FF
03:BA73   8   8   AND #$7F
03:BA75   8   8   BEQ $03:BAAF      ; Require nonzero low-seven-bit player health.
03:BA77   8   8   REP #$10          ; Widen X for both descriptor and player addresses.
03:BA79   8  16   LDX #$D39A
03:BA7C   8  16   STX $20           ; Temporarily install DB:$D39A.
03:BA7E   8  16   LDX #$09D8
03:BA81   8  16   JSL $08D865       ; Check overlap against player slot $09D8. CP3 first capture on t1135. The boss restores $D3A4 before consuming carry.
03:BA85   8  16   LDX #$D3A4
03:BA88   8  16   STX $20           ; Restore DB:$D3A4 before consuming carry.
03:BA8A   8  16   SEP #$10
03:BA8C   8   8   BCC $03:BAA8      ; No overlap skips acquisition.
03:BA8E   8   8   LDA #$01
03:BA90   8   8   STA $38           ; Latch a captive.
03:BA92   8   8   LDA #$70
03:BA94   8   8   JSL $00851E
03:BA98   8   8   INC $0A3C         ; Increment the player hold byte.
03:BA9B   8   8   JSL $08DBAC       ; Request the held animation and movement state.
03:BA9F   8   8   LDA #$06
03:BAA1   8   8   JSL $08C690       ; Install selector six.
03:BAA5   8   8   INC $1F54         ; Enable the arena capture override. Observed 0→1 on t1135. Player Y is then pinned to body Y minus 26.
03:BAA8   8   8   LDA $38
03:BAAA   8   8   BEQ $03:BAAF
03:BAAC   8   8   JSR $C0A5         ; Pin the player at the current integer position.
03:BAAF   8   8   JSR $C15E         ; Check the surface before advancing the script.
03:BAB2   8   8   JSR $C1C7
03:BAB5   8   8   RTS
```

### 03:BAB6

Test landing before checking the falling mouth.

```asm
; Source    M   X   Instruction       Interpretation
03:BAB6   8   8   JSL $00D98D       ; Take the gravity step.
03:BABA   8   8   JSR $C0B8         ; Combine terrain and camera-relative floor tests.
03:BABD   8   8   LDA $2B
03:BABF   8   8   AND #$04
03:BAC1   8   8   BEQ $03:BAF7      ; Only airborne updates check the mouth.
03:BAC3   8   8   LDA #$14
03:BAC5   8   8   JSL $00851E
03:BAC9   8   8   STZ $0000
03:BACC   8   8   REP #$20
03:BACE  16   8   STZ $0002
03:BAD1  16   8   STZ $0004
03:BAD4  16   8   SEP #$20
03:BAD6   8   8   LDA $11
03:BAD8   8   8   STA $0006
03:BADB   8   8   JSR $C008         ; Request a splash on landing.
03:BADE   8   8   LDA $38
03:BAE0   8   8   BEQ $03:BAF1      ; A missed grab returns to decision.
03:BAE2   8   8   REP #$20
03:BAE4  16   8   LDA #$FF00
03:BAE7  16   8   STA $1C           ; With a captive set upward speed to -256, or one pixel down per motion pass.
03:BAE9  16   8   SEP #$20
03:BAEB   8   8   LDA #$06
03:BAED   8   8   STA $03           ; Select pull-down.
03:BAEF   8   8   BRA $03:BB38      ; Bypass further grab tests and keep the player pinned.
```

### 03:BAF1

Leave an unsuccessful ambush.

```asm
; Source    M   X   Instruction       Interpretation
03:BAF1   8   8   STZ $02           ; Action zero selects the decision routine.
03:BAF3   8   8   STZ $03           ; Clear its nested phase.
03:BAF5   8   8   BRA $03:BB3F      ; Skip pinning and advance the script.
```

### 03:BAF7

Check the mouth while descending and pin an accepted player.

```asm
; Source    M   X   Instruction       Interpretation
03:BAF7   8   8   LDA $38
03:BAF9   8   8   BNE $03:BB38      ; Skip a new test if already holding the player.
03:BAFB   8   8   LDA $0A62
03:BAFE   8   8   BNE $03:BB3F      ; Skip a blocked player.
03:BB00   8   8   LDA $09FF
03:BB03   8   8   AND #$7F
03:BB05   8   8   BEQ $03:BB3F      ; Require a live player.
03:BB07   8   8   REP #$10
03:BB09   8  16   LDX #$D39A
03:BB0C   8  16   STX $20           ; Replace the descriptor for this test only.
03:BB0E   8  16   LDX #$09D8
03:BB11   8  16   JSL $08D865       ; Compare against the same player slot using word X.
03:BB15   8  16   LDX #$D3A4
03:BB18   8  16   STX $20           ; Restore the jump descriptor before the carry branch.
03:BB1A   8  16   SEP #$10
03:BB1C   8   8   BCC $03:BB38      ; Carry clear leaves the capture flag unset.
03:BB1E   8   8   LDA #$01
03:BB20   8   8   STA $38           ; Latch the new capture.
03:BB22   8   8   LDA #$70
03:BB24   8   8   JSL $00851E
03:BB28   8   8   INC $0A3C         ; Increment the hold byte.
03:BB2B   8   8   JSL $08DBAC       ; Request held state.
03:BB2F   8   8   LDA #$06
03:BB31   8   8   JSL $08C690
03:BB35   8   8   INC $1F54         ; Signal the arena override.
03:BB38   8   8   LDA $38
03:BB3A   8   8   BEQ $03:BB3F
03:BB3C   8   8   JSR $C0A5         ; Pin an existing or new captive.
03:BB3F   8   8   JSR $C1C7         ; Advance once regardless of capture.
03:BB42   8   8   RTS
```

### 03:BB43

Pull the captive below the camera.

```asm
; Source    M   X   Instruction       Interpretation
03:BB43   8   8   JSL $00D9AF       ; Move using the fixed downward step.
03:BB47   8   8   REP #$20
03:BB49  16   8   LDA $1E60
03:BB4C  16   8   CLC
03:BB4D  16   8   ADC #$00E0        ; Compare camera Y plus 224 against the new integer Y.
03:BB50  16   8   CMP $08
03:BB52  16   8   SEP #$20
03:BB54   8   8   BPL $03:BB60      ; Do not start biting at equality.
03:BB56   8   8   LDA #$08
03:BB58   8   8   STA $03           ; Select the bite loop once below that boundary.
03:BB5A   8   8   STZ $39           ; Clear the low byte of the struggle counter.
03:BB5C   8   8   LDA #$50
03:BB5E   8   8   STA $34           ; Set the first damage delay to 80. On t1225 body Y=1505 gives player Y=1479 and 80 calls to first damage.
03:BB60   8   8   JSR $C0A5         ; Pin the player before the script step.
03:BB63   8   8   JSR $C1C7
03:BB66   8   8   RTS
```

### 03:BB67

Apply periodic damage and renew the hold.

```asm
; Source    M   X   Instruction       Interpretation
03:BB67   8   8   LDA #$01
03:BB69   8   8   STA $0A3C         ; Maintain the player hold byte at one.
03:BB6C   8   8   DEC $34
03:BB6E   8   8   BNE $03:BB7D      ; A nonzero timer skips the damage request.
03:BB70   8   8   LDA #$40
03:BB72   8   8   STA $34           ; Reload 64 for later damage intervals.
03:BB74   8   8   LDA #$01
03:BB76   8   8   STA $09FE         ; Store a damage request of one.
03:BB79   8   8   JSL $08DBE4       ; Invoke the shared player damage path. Observed on t1305 and t1369 with no struggle, reducing 14 HP to 13 and 12.
03:BB7D   8   8   LDA $09FF
03:BB80   8   8   AND #$7F
03:BB82   8   8   BEQ $03:BBBE      ; A defeated player skips the struggle test.
03:BB84   8   8   LDA $34
03:BB86   8   8   CMP #$26
03:BB88   8   8   BNE $03:BB91      ; Only timer value 38 renews the hold here.
03:BB8A   8   8   INC $0A3C         ; Increment the hold byte.
03:BB8D   8   8   JSL $08DBAC       ; Reissue the held state. Observed on t1267 and t1331 when timer=38. +$64 of the player slot reads 2.
```

### 03:BB91

Count eligible recorded input edges and turn a struggling player.

```asm
; Source    M   X   Instruction       Interpretation
03:BB91   8   8   REP #$20
03:BB93  16   8   LDA $0A78         ; Read the saved input word in 16-bit mode.
03:BB96  16   8   AND #$0300        ; Horizontal presses are tested separately.
03:BB99  16   8   BEQ $03:BBA4
03:BB9B  16   8   LDA $0A41
03:BB9E  16   8   EOR #$0040        ; Toggle bit 6 of the player attribute word on a horizontal press.
03:BBA1  16   8   STA $0A41
03:BBA4  16   8   LDA $0A78
03:BBA7  16   8   AND #$CFF0        ; Use the broader $CFF0 mask for struggle progress.
03:BBAA  16   8   BEQ $03:BBAE      ; No matching bit leaves the count alone.
03:BBAC  16   8   INC $39           ; This is a word increment spanning +$39 and +$3A. Multiple matching bits still produce just one increment.
03:BBAE  16   8   SEP #$20          ; Return to byte mode before reading the low count.
03:BBB0   8   8   LDA $39
03:BBB2   8   8   CMP #$24
03:BBB4   8   8   BMI $03:BBBE      ; Under the normal count sequence, values below 36 continue the bite loop.
03:BBB6   8   8   LDA #$0A
03:BBB8   8   8   STA $03           ; Select escape. Alternating Right and Left on t1226..1261 reaches 36 while the first damage timer still holds 44. Holding Right counts once.
03:BBBA   8   8   JSL $08DBAC       ; Refresh the hold one last time.
03:BBBE   8   8   JSR $C0A5         ; Pin the captive even on the threshold update.
03:BBC1   8   8   JSR $C1C7
03:BBC4   8   8   RTS
```

### 03:BBC5

Lift and release at the camera-relative boundary.

```asm
; Source    M   X   Instruction       Interpretation
03:BBC5   8   8   REP #$20
03:BBC7  16   8   DEC $09E0         ; Move player integer Y up one pixel before testing.
03:BBCA  16   8   LDA $1E60
03:BBCD  16   8   CLC               ; Use camera Y plus 184.
03:BBCE  16   8   ADC #$00B8
03:BBD1  16   8   CMP $09E0
03:BBD4  16   8   SEP #$20
03:BBD6   8   8   BMI $03:BC29      ; Continue lifting while the new player Y remains greater.
03:BBD8   8   8   LDA #$0C
03:BBDA   8   8   STA $03           ; Select retry.
03:BBDC   8   8   STZ $38           ; Clear the capture flag.
03:BBDE   8   8   STZ $0A3C         ; Clear the player hold byte.
03:BBE1   8   8   JSR $C1CC         ; Request release for a living player.
03:BBE4   8   8   STZ $1F54         ; Clear the arena override. Observed on t1276 at player Y=1464. The retry timer is set and decremented on this same pass.
03:BBE7   8   8   LDA #$60
03:BBE9   8   8   STA $34           ; Seed 96 then fall into the first decrement.
```

### 03:BBEB

Retry from a horizontally displaced launch point.

```asm
; Source    M   X   Instruction       Interpretation
03:BBEB   8   8   DEC $34           ; The release pass consumes one count, leaving 95.
03:BBED   8   8   BNE $03:BC29      ; Wait for zero.
03:BBEF   8   8   LDA #$02
03:BBF1   8   8   STA $03           ; Return to the rise phase.
03:BBF3   8   8   LDA #$05
03:BBF5   8   8   JSL $08C690
03:BBF9   8   8   STZ $26           ; Disable ordinary contact damage.
03:BBFB   8   8   REP #$20
03:BBFD  16   8   LDA $09DD
03:BC00  16   8   CLC
03:BC01  16   8   ADC #$0060        ; Try player X plus 96.
03:BC04  16   8   STA $05
03:BC06  16   8   SEC
03:BC07  16   8   SBC $1E5D
03:BC0A  16   8   CLC               ; Subtract 32 more from the camera-relative candidate.
03:BC0B  16   8   ADC #$FFE0
03:BC0E  16   8   CMP #$00C0
03:BC11  16   8   BCC $03:BC1B      ; Keep the candidate when the unsigned result is below 192, corresponding to a relative X in [32,224).
03:BC13  16   8   LDA $05
03:BC15  16   8   SEC
03:BC16  16   8   SBC #$00C0        ; Otherwise move it 192 pixels left.
03:BC19  16   8   STA $05
03:BC1B  16   8   STZ $1A           ; Clear horizontal velocity.
03:BC1D  16   8   LDA #$0800
03:BC20  16   8   STA $1C           ; Reload upward speed 2048. This retry does not reset integer Y. At t1371 body X becomes 3958, Y remains 1505. The first motion is deferred.
03:BC22  16   8   LDA #$D3A4
03:BC25  16   8   STA $20           ; Restore the jump descriptor.
03:BC27  16   8   SEP #$20
03:BC29   8   8   RTS
```

### 03:BC2A

Dispatch the optional lure.

```asm
; Source    M   X   Instruction       Interpretation
03:BC2A   8   8   LDX $03
03:BC2C   8   8   JMP ($BC2F,X)     ; Two phase words select the child request or the delay.
```

### 03:BC33

Request a lure without waiting for a free slot.

```asm
; Source    M   X   Instruction       Interpretation
03:BC33   8   8   LDA #$02
03:BC35   8   8   STA $03           ; Select the wait phase.
03:BC37   8   8   LDA #$02
03:BC39   8   8   STA $0000         ; Select child subtype two.
03:BC3C   8   8   REP #$20
03:BC3E  16   8   STZ $0002         ; Clear both word offsets.
03:BC41  16   8   STZ $0004
03:BC44  16   8   SEP #$20
03:BC46   8   8   JSR $C008         ; Attempt a child. This caller does not refresh scratch $0006 before the helper reads it. Both t1133 probes copy $02 from scratch into +$11. End-of-pass scratch is already reused and cannot identify the original argument.
03:BC49   8   8   LDA #$70
03:BC4B   8   8   STA $34           ; Load a 112-call delay regardless of allocation.
03:BC4D   8   8   RTS
```

### 03:BC4E

Return to the ambush after the lure.

```asm
; Source    M   X   Instruction       Interpretation
03:BC4E   8   8   DEC $34
03:BC50   8   8   BNE $03:BC58      ; Wait while the counter remains nonzero.
03:BC52   8   8   LDA #$06
03:BC54   8   8   STA $02           ; Switch to action six.
03:BC56   8   8   STZ $03           ; Reset its phase.
03:BC58   8   8   RTS
```

### 03:BC59

Dispatch the wheel volley.

```asm
; Source    M   X   Instruction       Interpretation
03:BC59   8   8   LDX $03
03:BC5B   8   8   JMP ($BC5E,X)     ; The three words distinguish setup, marker processing and recovery.
```

### 03:BC64

Select a two- or four-wheel sequence.

```asm
; Source    M   X   Instruction       Interpretation
03:BC64   8   8   LDA #$02
03:BC66   8   8   STA $03           ; Move to the throw phase.
03:BC68   8   8   LDA #$00
03:BC6A   8   8   JSL $08C690       ; Install selector zero.
03:BC6E   8   8   JSL $08CB42       ; Use exactly one random draw.
03:BC72   8   8   AND #$03
03:BC74   8   8   CLC
03:BC75   8   8   ADC #$02
03:BC77   8   8   AND #$FE          ; Adding two to the low two bits and clearing bit zero yields two or four.
03:BC79   8   8   STA $34           ; Store the number of throws.
03:BC7B   8   8   STZ $3A           ; Clear the ordinal and continue into the marker test.
```

### 03:BC7D

Alternate the two wheel requests.

```asm
; Source    M   X   Instruction       Interpretation
03:BC7D   8   8   JSR $C0D0         ; Reevaluate facing before each marker test.
03:BC80   8   8   BIT $0F
03:BC82   8   8   BVC $03:BCC1      ; Only marker bit 6 permits a throw.
03:BC84   8   8   LDA $3A
03:BC86   8   8   AND #$01
03:BC88   8   8   ASL A
03:BC89   8   8   CLC
03:BC8A   8   8   ADC #$04          ; Construct child subtype four or six from the low ordinal bit.
03:BC8C   8   8   STA $0000
03:BC8F   8   8   REP #$20
03:BC91  16   8   STZ $0002         ; Default X offset is zero.
03:BC94  16   8   LDA $3A
03:BC96  16   8   AND #$0001
03:BC99  16   8   BEQ $03:BCA1      ; Even throws keep that default.
03:BC9B  16   8   LDA #$FFF0
03:BC9E  16   8   STA $0002         ; Odd throws use a facing-relative offset of minus 16.
03:BCA1  16   8   LDA #$FFFA        ; The immediate $FFFA is loaded but never stored as Y.
03:BCA4  16   8   STZ $0004         ; Both wheel requests explicitly clear the Y offset word.
03:BCA7  16   8   SEP #$20
03:BCA9   8   8   LDA $11
03:BCAB   8   8   STA $0006         ; Publish current flags for the child.
03:BCAE   8   8   JSR $C008         ; Attempt the allocation.
03:BCB1   8   8   INC $3A           ; Advance the ordinal even if the pool was full.
03:BCB3   8   8   LDA $3A
03:BCB5   8   8   CMP $34
03:BCB7   8   8   BNE $03:BCC1      ; Continue while the target count is unmet.
03:BCB9   8   8   LDA #$3C
03:BCBB   8   8   STA $34           ; After the last throw, load a 60-call delay.
03:BCBD   8   8   LDA #$04
03:BCBF   8   8   STA $03           ; Select recovery.
03:BCC1   8   8   JSR $C1C7         ; Advance the current script.
03:BCC4   8   8   RTS
```

### 03:BCC5

Recover from the last throw.

```asm
; Source    M   X   Instruction       Interpretation
03:BCC5   8   8   DEC $34
03:BCC7   8   8   BNE $03:BCCD      ; Keep waiting until the timer reaches zero.
03:BCC9   8   8   STZ $02           ; Return to decision.
03:BCCB   8   8   STZ $03
03:BCCD   8   8   JSR $C1C7         ; Advance before returning.
03:BCD0   8   8   RTS
```

### 03:BCD1

Dispatch the drill sequence.

```asm
; Source    M   X   Instruction       Interpretation
03:BCD1   8   8   LDX $03
03:BCD3   8   8   JMP ($BCD6,X)     ; Nine words span preparation through recovery.
```

### 03:BCE8

Arm the drill only when the shared latch permits it.

```asm
; Source    M   X   Instruction       Interpretation
03:BCE8   8   8   LDA #$08
03:BCEA   8   8   JSL $08C690       ; Request selector eight before checking $1F55.
03:BCEE   8   8   LDA $1F55
03:BCF1   8   8   BNE $03:BD2D      ; Nonzero jumps to the return without changing phase.
03:BCF3   8   8   LDA #$02
03:BCF5   8   8   STA $03           ; Select rise.
03:BCF7   8   8   REP #$20
03:BCF9  16   8   STZ $1A           ; Clear horizontal velocity.
03:BCFB  16   8   LDA #$0640
03:BCFE  16   8   STA $1C           ; Load upward speed 1600.
03:BD00  16   8   LDA #$D3A4
03:BD03  16   8   STA $20           ; Use the jump descriptor.
03:BD05  16   8   SEP #$20
03:BD07   8   8   JSR $C0D0         ; Reevaluate facing.
03:BD0A   8   8   REP #$20
03:BD0C  16   8   LDA #$FFC8
03:BD0F  16   8   BIT $10
03:BD11  16   8   BVC $03:BD16      ; Word BIT reads facing through bit 6 of +$11.
03:BD13  16   8   LDA #$0038        ; A rightward probe uses plus 56 instead of minus 56.
03:BD16  16   8   CLC
03:BD17  16   8   ADC $05
03:BD19  16   8   SEC
03:BD1A  16   8   SBC $1E5D
03:BD1D  16   8   CLC
03:BD1E  16   8   ADC #$FFF0        ; Subtract a further 16 pixels from the projected camera-relative X.
03:BD21  16   8   CMP #$00E0
03:BD24  16   8   BCC $03:BD2D      ; Keep facing if the unsigned result is below 224.
03:BD26  16   8   LDA $11
03:BD28  16   8   EOR #$0040        ; Otherwise reverse bit 6.
03:BD2B  16   8   STA $11
03:BD2D  16   8   SEP #$20          ; The blocked path arrives with byte A, the probe path with word A. Normalize before returning.
03:BD2F   8   8   RTS
```

### 03:BD30

Stop upward motion on the first negative step.

```asm
; Source    M   X   Instruction       Interpretation
03:BD30   8   8   JSL $00D98D       ; Apply gravity.
03:BD34   8   8   REP #$20
03:BD36  16   8   LDA $1C
03:BD38  16   8   BPL $03:BD42      ; A zero result remains in ascent.
03:BD3A  16   8   STZ $1C           ; Clear vertical speed once negative.
03:BD3C  16   8   SEP #$20
03:BD3E   8   8   LDA #$04
03:BD40   8   8   STA $03           ; Select alignment.
03:BD42   8   8   SEP #$20          ; Both branches restore byte A before advancing.
03:BD44   8   8   JSR $C1C7
03:BD47   8   8   RTS
```

### 03:BD48

Align the drill with the player or the lower threshold.

```asm
; Source    M   X   Instruction       Interpretation
03:BD48   8   8   JSL $00D98D       ; Integrate before checking the thresholds.
03:BD4C   8   8   REP #$20
03:BD4E  16   8   LDA $08
03:BD50  16   8   SEC
03:BD51  16   8   SBC #$00B8
03:BD54  16   8   CMP $1E60
03:BD57  16   8   BPL $03:BD60      ; Stop if boss Y minus 184 reaches the camera top.
03:BD59  16   8   LDA $08
03:BD5B  16   8   CMP $09E0
03:BD5E  16   8   BMI $03:BD6D      ; Otherwise remain in this phase only while above the player.
03:BD60  16   8   STZ $1C           ; Clear vertical speed.
03:BD62  16   8   LDA #$D3AE
03:BD65  16   8   STA $20           ; Select the drill descriptor.
03:BD67  16   8   SEP #$20
03:BD69   8   8   LDA #$06
03:BD6B   8   8   STA $03           ; Advance to the windup phase.
03:BD6D   8   8   SEP #$20          ; Normalize the two accumulator widths on entry to the script step.
03:BD6F   8   8   JSR $C1C7
03:BD72   8   8   RTS
```

### 03:BD73

Wait for the marker and the shared transfer latch.

```asm
; Source    M   X   Instruction       Interpretation
03:BD73   8   8   LDA $0F
03:BD75   8   8   BPL $03:BDB3      ; Before the end marker, advance normally.
03:BD77   8   8   LDA $1F38
03:BD7A   8   8   BNE $03:BDB2      ; An occupied latch at the marker returns without advancing.
03:BD7C   8   8   LDA #$08
03:BD7E   8   8   STA $03           ; Select horizontal charge.
03:BD80   8   8   REP #$20
03:BD82  16   8   LDA #$FC80
03:BD85  16   8   BIT $10
03:BD87  16   8   BVC $03:BD8C      ; Facing selects signed speed -896 or +896.
03:BD89  16   8   LDA #$0380
03:BD8C  16   8   STA $1A           ; Store the speed in subpixels.
03:BD8E  16   8   SEP #$20
03:BD90   8   8   LDA $7F8263
03:BD94   8   8   STA $18           ; Switch to the alternate attribute source.
03:BD96   8   8   LDA $11
03:BD98   8   8   AND #$C0          ; Retain the two orientation bits.
03:BD9A   8   8   ORA $7F8363
03:BD9E   8   8   STA $11
03:BDA0   8   8   LDA #$63
03:BDA2   8   8   STA $10           ; Switch resource selector.
03:BDA4   8   8   LDA #$62
03:BDA6   8   8   STA $16           ; Set alternate assembly offset $62.
03:BDA8   8   8   LDA #$00
03:BDAA   8   8   JSL $08C690       ; Install its selector zero.
03:BDAE   8   8   JSL $08C9B8       ; Invoke the shared transfer service.
03:BDB2   8   8   RTS
```

### 03:BDB3

Advance the unfinished windup.

```asm
; Source    M   X   Instruction       Interpretation
03:BDB3   8   8   JSR $C1C7         ; Only the pre-marker branch advances here.
03:BDB6   8   8   RTS
```

### 03:BDB7

Probe terrain after moving the drill.

```asm
; Source    M   X   Instruction       Interpretation
03:BDB7   8   8   JSL $00D9AF       ; Integrate the horizontal step.
03:BDBB   8   8   LDA $09CC
03:BDBE   8   8   AND #$0F
03:BDC0   8   8   BNE $03:BDC8      ; Skip the periodic request unless the frame low nibble is zero.
03:BDC2   8   8   LDA #$71
03:BDC4   8   8   JSL $00851E
03:BDC8   8   8   LDA #$DB          ; Start with signed offset -37.
03:BDCA   8   8   BIT $11
03:BDCC   8   8   BVC $03:BDD0      ; Facing right changes the offset to +37.
03:BDCE   8   8   LDA #$25
03:BDD0   8   8   STA $29           ; Store the horizontal probe displacement.
03:BDD2   8   8   STZ $2A           ; No vertical probe displacement.
03:BDD4   8   8   JSL $08CB5C       ; Read the terrain code for the displaced position.
03:BDD8   8   8   CMP #$00
03:BDDA   8   8   BEQ $03:BDF0      ; Zero permits continued charging.
03:BDDC   8   8   STZ $1A           ; Stop horizontal motion on any nonzero result.
03:BDDE   8   8   STZ $1B
03:BDE0   8   8   CMP #$3E
03:BDE2   8   8   BNE $03:BDE8      ; All blocking codes except $3E request grinding.
03:BDE4   8   8   LDA #$0C
03:BDE6   8   8   BRA $03:BDEE      ; Code $3E goes directly to phase $0C.
```

### 03:BDE8

Select grinding or continue movement.

```asm
; Source    M   X   Instruction       Interpretation
03:BDE8   8   8   LDA #$3C
03:BDEA   8   8   STA $34           ; Set a 60-call countdown for a normal obstruction.
03:BDEC   8   8   LDA #$0A
03:BDEE   8   8   STA $03           ; Write grind or drop phase.
03:BDF0   8   8   LDA $1F38
03:BDF3   8   8   BNE $03:BDF8      ; An occupied transfer latch suppresses script advancement.
03:BDF5   8   8   JSR $C1C7
03:BDF8   8   8   JSL $08C9B8       ; Still invoke the transfer helper.
03:BDFC   8   8   RTS
```

### 03:BDFD

Grind, edit the wall and feed the transfer service.

```asm
; Source    M   X   Instruction       Interpretation
03:BDFD   8   8   DEC $34           ; Decrement the timer first.
03:BDFF   8   8   BNE $03:BE08      ; Do not patch the wall until expiration.
03:BE01   8   8   LDA #$0C
03:BE03   8   8   STA $03           ; Select drop.
03:BE05   8   8   JSR $C0E1         ; Replace one foreground map word at the end of grinding.
03:BE08   8   8   LDA $09CC
03:BE0B   8   8   AND #$03
03:BE0D   8   8   BNE $03:BE18      ; Every fourth global tick requests debris, including the expiration call if aligned.
03:BE0F   8   8   LDA #$72
03:BE11   8   8   JSL $00851E
03:BE15   8   8   JSR $C043         ; Attempt a debris slot.
03:BE18   8   8   LDA $1F38
03:BE1B   8   8   BNE $03:BE20      ; The transfer latch gates only the advance here.
03:BE1D   8   8   JSR $C1C7
03:BE20   8   8   JSL $08C9B8       ; Request transfer.
03:BE24   8   8   RTS
```

### 03:BE25

Restore the body and fall in the same update.

```asm
; Source    M   X   Instruction       Interpretation
03:BE25   8   8   LDA #$0E
03:BE27   8   8   STA $03           ; Set fall phase.
03:BE29   8   8   JSR $C1AE         ; Restore the normal assembly.
03:BE2C   8   8   LDA #$10
03:BE2E   8   8   JSL $08C690       ; Select program 16.
03:BE32   8   8   JSL $00D98D       ; Fall through into gravity and motion.
03:BE36   8   8   JSR $C0B8         ; Test terrain and the arena floor.
03:BE39   8   8   LDA $2B
03:BE3B   8   8   AND #$04
03:BE3D   8   8   BEQ $03:BE49      ; Continue falling without a landing report.
03:BE3F   8   8   LDA #$10
03:BE41   8   8   STA $03           ; Enter recovery.
03:BE43   8   8   LDA #$11
03:BE45   8   8   JSL $08C690       ; Install selector 17.
03:BE49   8   8   JSR $C1C7         ; Advance in either case.
03:BE4C   8   8   RTS
```

### 03:BE4D

Finish drill recovery.

```asm
; Source    M   X   Instruction       Interpretation
03:BE4D   8   8   BIT $0F
03:BE4F   8   8   BPL $03:BE55      ; Wait for bit 7.
03:BE51   8   8   STZ $02           ; Clear action and phase on completion.
03:BE53   8   8   STZ $03
03:BE55   8   8   JSR $C1C7         ; Advance the script.
03:BE58   8   8   RTS
```

### 03:BE59

Dispatch guard and retaliation.

```asm
; Source    M   X   Instruction       Interpretation
03:BE59   8   8   LDX $03
03:BE5B   8   8   JMP ($BE5E,X)     ; Seven words cover opening, windup, interception, swallowing, digestion, counter and closure.
```

### 03:BE6C

Open guard and arm its interception timer.

```asm
; Source    M   X   Instruction       Interpretation
03:BE6C   8   8   LDA #$02
03:BE6E   8   8   STA $03           ; Advance to windup.
03:BE70   8   8   LDA #$01
03:BE72   8   8   JSL $08C690       ; Install selector one.
03:BE76   8   8   JSR $C0D0         ; Update facing.
03:BE79   8   8   LDA $0F
03:BE7B   8   8   BPL $03:BE85      ; Wait for the end marker.
03:BE7D   8   8   LDA #$04
03:BE7F   8   8   STA $03           ; Select interception.
03:BE81   8   8   LDA #$3C
03:BE83   8   8   STA $34           ; Load timer 60.
03:BE85   8   8   JSR $C150         ; Run the attribute toggle.
03:BE88   8   8   JSR $C1C7         ; Advance the script.
03:BE8B   8   8   RTS
```

### 03:BE8C

Scan through timer zero and close only after underflow.

```asm
; Source    M   X   Instruction       Interpretation
03:BE8C   8   8   DEC $34           ; Decrement before testing the sign.
03:BE8E   8   8   BPL $03:BEA1      ; Counts 59 through zero give 60 eligible scans.
03:BE90   8   8   LDA #$0C
03:BE92   8   8   STA $03           ; Underflow selects closure.
03:BE94   8   8   LDA #$02
03:BE96   8   8   JSL $08C690       ; Install selector two.
03:BE9A   8   8   LDA #$04
03:BE9C   8   8   STA $34           ; Store four in the shared timer.
03:BE9E   8   8   JMP $BEEC         ; Join the normal guard presentation tail.
```

### 03:BEA1

Check up to nine incoming weapon slots in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
03:BEA1   8   8   JSR $C0D0         ; Update facing before the scan.
03:BEA4   8   8   LDA #$05
03:BEA6   8   8   STA $28           ; Use receiver row five for the interception pass.
03:BEA8   8   8   REP #$30
03:BEAA  16  16   LDA #$D3B8
03:BEAD  16  16   STA $20           ; Install the mouth interception descriptor.
03:BEAF  16  16   SEP #$20
03:BEB1   8  16   LDX #$10D8        ; Begin at player weapon slot $10D8.
03:BEB4   8  16   SEP #$20          ; First entry has byte A. The loop back edge carries word A. Each probe uses byte A and word X.
03:BEB6   8  16   LDA $0000,X
03:BEB9   8  16   BEQ $03:BEC6      ; Ignore empty slots.
03:BEBB   8  16   LDA $0030,X
03:BEBE   8  16   BNE $03:BEC6      ; Ignore a slot with nonzero +$30.
03:BEC0   8  16   JSL $08D865       ; Test overlap with the current indexed slot.
03:BEC4   8  16   BCS $03:BED6      ; First positive carry reaches the acquisition path.
03:BEC6   8  16   REP #$21
03:BEC8  16  16   TXA
03:BEC9  16  16   ADC #$0040        ; Step by 64 bytes.
03:BECC  16  16   TAX
03:BECD  16  16   CMP #$1318        ; Exclusive end $1318. Last slot starts at $12D8.
03:BED0  16  16   BCC $03:BEB4      ; Continue below the limit.
03:BED2  16  16   SEP #$30          ; Restore byte widths after exhaustion.
03:BED4   8   8   BRA $03:BEEC      ; Skip acquisition.
```

### 03:BED6

Resolve the selected contact and remember the receiver result.

```asm
; Source    M   X   Instruction       Interpretation
03:BED6   8  16   SEP #$30          ; The hit branch arrives with byte A and word X.
03:BED8   8   8   JSL $08D79A       ; Invoke the shared weapon receiver. It performs its own scan.
03:BEDC   8   8   LDA $1F2F         ; Use the shared resolved weapon byte. No return flag is checked here.
03:BEDF   8   8   STA $1F56         ; Store it in the arena-level capture byte.
03:BEE2   8   8   LDA #$06
03:BEE4   8   8   STA $03           ; Begin swallowing.
03:BEE6   8   8   LDA #$02
03:BEE8   8   8   JSL $08C690       ; Install selector two.
03:BEEC   8   8   JSR $C150         ; Run the same attribute step on a miss or timeout.
03:BEEF   8   8   JSR $C1C7         ; Advance the new program immediately.
03:BEF2   8   8   RTS
```

### 03:BEF3

Switch to the swallow descriptor and wait for digestion.

```asm
; Source    M   X   Instruction       Interpretation
03:BEF3   8   8   REP #$20
03:BEF5  16   8   LDA #$D3C2
03:BEF8  16   8   STA $20           ; Use DB:$D3C2.
03:BEFA  16   8   SEP #$20
03:BEFC   8   8   LDA #$10
03:BEFE   8   8   STA $28           ; Set receiver row $10.
03:BF00   8   8   LDA $0F
03:BF02   8   8   BPL $03:BF0E      ; Continue swallowing before the marker.
03:BF04   8   8   LDA #$08
03:BF06   8   8   STA $03           ; Select digestion.
03:BF08   8   8   LDA #$03
03:BF0A   8   8   JSL $08C690       ; Install selector three.
03:BF0E   8   8   JSR $C150
03:BF11   8   8   JSR $C1C7         ; Advance on the transition itself.
03:BF14   8   8   RTS
```

### 03:BF15

Look up retaliation eligibility at the digestion marker.

```asm
; Source    M   X   Instruction       Interpretation
03:BF15   8   8   LDA $0F
03:BF17   8   8   BPL $03:BF3F      ; Wait until the end flag is set.
03:BF19   8   8   LDX $1F56         ; Use the saved weapon byte directly, with no local bounds test.
03:BF1C   8   8   LDA $D444,X       ; Load one byte at DB:$D444 plus X.
03:BF1F   8   8   BEQ $03:BF33      ; Zero returns to ordinary decisions.
03:BF21   8   8   LDA #$0A
03:BF23   8   8   STA $03           ; Select retaliation.
03:BF25   8   8   LDA #$01
03:BF27   8   8   JSL $08C690       ; Install selector one.
03:BF2B   8   8   LDA #$01
03:BF2D   8   8   STA $34           ; Set the first interval to one.
03:BF2F   8   8   STZ $3A           ; Reset the ordinal.
03:BF31   8   8   BRA $03:BF3F      ; Use the common advancement tail.
```

### 03:BF33

Reject a non-retaliating weapon.

```asm
; Source    M   X   Instruction       Interpretation
03:BF33   8   8   LDA $36
03:BF35   8   8   AND #$FD
03:BF37   8   8   STA $36           ; Clear the alternating attribute bit.
03:BF39   8   8   STZ $02           ; Return to decision and reset phase.
03:BF3B   8   8   STZ $03
03:BF3D   8   8   BRA $03:BF42      ; Skip the toggle but still advance.
```

### 03:BF3F

Advance digestion or the new counter selector.

```asm
; Source    M   X   Instruction       Interpretation
03:BF3F   8   8   JSR $C150         ; Toggle on the eligible global ticks.
03:BF42   8   8   JSR $C1C7         ; Advance one script step.
03:BF45   8   8   RTS
```

### 03:BF46

Count marker-qualified intervals before firing.

```asm
; Source    M   X   Instruction       Interpretation
03:BF46   8   8   LDA $0F
03:BF48   8   8   BPL $03:BF91      ; Only end-marker calls update the timer.
03:BF4A   8   8   JSR $C0D0         ; Reevaluate facing first.
03:BF4D   8   8   DEC $34
03:BF4F   8   8   BNE $03:BF91      ; Nonzero counts take the common tail.
03:BF51   8   8   LDA #$28
03:BF53   8   8   STA $34           ; Reset the interval to 40.
03:BF55   8   8   INC $3A           ; Increment the ordinal before comparing.
03:BF57   8   8   LDA $3A
03:BF59   8   8   CMP #$05
03:BF5B   8   8   BMI $03:BF69      ; Ordinals one through four each request a shot.
03:BF5D   8   8   LDA #$0C
03:BF5F   8   8   STA $03           ; The fifth selects close instead.
03:BF61   8   8   LDA #$02
03:BF63   8   8   JSL $08C690       ; Install the close selector.
03:BF67   8   8   BRA $03:BF91      ; Skip the child request.
```

### 03:BF69

Request one counter projectile.

```asm
; Source    M   X   Instruction       Interpretation
03:BF69   8   8   REP #$21          ; Clear carry and widen A. The random helper preserves status.
03:BF6B  16   8   JSL $08CB42
03:BF6F  16   8   AND #$0002        ; Select zero or two.
03:BF72  16   8   ADC #$0008        ; Obtain subtype eight or ten.
03:BF75  16   8   STA $0000
03:BF78  16   8   LDA #$FFE0
03:BF7B  16   8   STA $0002         ; Use a facing-relative X offset of -32.
03:BF7E  16   8   STZ $0004         ; Clear Y displacement.
03:BF81  16   8   SEP #$20
03:BF83   8   8   LDA $11
03:BF85   8   8   STA $0006         ; Pass the current attributes.
03:BF88   8   8   JSR $C008         ; Failure still consumes the interval.
03:BF8B   8   8   LDA #$13
03:BF8D   8   8   JSL $00851E
03:BF91   8   8   JSR $C150         ; Toggle the saved attributes.
03:BF94   8   8   JSR $C1C7         ; Advance the script.
03:BF97   8   8   RTS
```

### 03:BF98

End guard on the close marker.

```asm
; Source    M   X   Instruction       Interpretation
03:BF98   8   8   LDA $0F
03:BF9A   8   8   BPL $03:BFA8      ; Without a marker retain guard.
03:BF9C   8   8   LDA $36
03:BF9E   8   8   AND #$FD
03:BFA0   8   8   STA $36           ; Clear the alternating bit.
03:BFA2   8   8   STZ $02           ; Return to the decision state.
03:BFA4   8   8   STZ $03
03:BFA6   8   8   BRA $03:BFAB      ; Skip this pass's toggle.
```

### 03:BFA8

Finish the guard update.

```asm
; Source    M   X   Instruction       Interpretation
03:BFA8   8   8   JSR $C150         ; Toggle while closing.
03:BFAB   8   8   JSR $C1C7         ; Advance even if the action changed.
03:BFAE   8   8   RTS
```

### 03:BFAF

Poll the shared defeat sequence.

```asm
; Source    M   X   Instruction       Interpretation
03:BFAF   8   8   LDA $11
03:BFB1   8   8   AND #$F1
03:BFB3   8   8   ORA $36
03:BFB5   8   8   STA $11           ; Restore saved attributes.
03:BFB7   8   8   LDA $33
03:BFB9   8   8   BMI $03:BFC3      ; The sign bit of +$33 selects completion.
03:BFBB   8   8   JSR $C1C7         ; Advance the current script while waiting.
03:BFBE   8   8   JSL $2ABFCB       ; Invoke the bank $2A sequence with action +$02 selecting its internal phase.
03:BFC2   8   8   RTS
```

### 03:BFC3

Finish a normal stage or an already-cleared visit.

```asm
; Source    M   X   Instruction       Interpretation
03:BFC3   8   8   JSL $08E2DF       ; Check the stage index directly.
03:BFC7   8   8   BEQ $03:BFD9      ; A rematch takes the other route.
03:BFC9   8   8   STZ $1F2C         ; Release the normal defeat flag.
03:BFCC   8   8   LDA #$FF
03:BFCE   8   8   STA $1FC1         ; Mark this stage complete.
03:BFD1   8   8   INC $1F36         ; Increment the transition byte.
03:BFD4   8   8   JSL $00DB5C       ; Both exits clear this slot without rearming the placement.
03:BFD8   8   8   RTS
```

### 03:BFD9

Finish the stage twelve rematch.

```asm
; Source    M   X   Instruction       Interpretation
03:BFD9   8   8   JSL $08E2F1       ; $08:E2F1 writes checkpoint one and sets $1F36 to $80.
03:BFDD   8   8   LDA #$80
03:BFDF   8   8   TSB $1FD9         ; Set bit 7 of $1FD9 while retaining the lower bits.
03:BFE2   8   8   BRA $03:BFD4      ; Join slot teardown after the normal clear writes.
```

### 03:BFE4

Apply the hit flash and count it down.

```asm
; Source    M   X   Instruction       Interpretation
03:BFE4   8   8   LDA $35
03:BFE6   8   8   BEQ $03:C007      ; Zero bypasses the entire helper.
03:BFE8   8   8   LDA $11
03:BFEA   8   8   AND #$F1
03:BFEC   8   8   ORA $36
03:BFEE   8   8   STA $11           ; Restore the saved attribute bits.
03:BFF0   8   8   LDA $09CC
03:BFF3   8   8   LSR A
03:BFF4   8   8   LSR A
03:BFF5   8   8   BCC $03:BFFB      ; The second shift tests bit 1 of $09CC via carry.
03:BFF7   8   8   LDA #$0E
03:BFF9   8   8   TRB $11           ; When set, temporarily clear bits 1 through 3.
03:BFFB   8   8   DEC $35           ; Count down even if the hit occurred this pass.
03:BFFD   8   8   BNE $03:C007      ; On expiration restore the saved bits immediately.
03:BFFF   8   8   LDA $11
03:C001   8   8   AND #$F1
03:C003   8   8   ORA $36
03:C005   8   8   STA $11           ; Publish the final restored attribute byte.
03:C007   8   8   RTS
```

### 03:C008

Request one hostile child slot.

```asm
; Source    M   X   Instruction       Interpretation
03:C008   8   8   PHP               ; Save the caller status, including index width and carry.
03:C009   8   8   SEP #$20
03:C00B   8   8   JSL $00DB1C       ; $00:DB1C searches eight $40-byte slots from $1318 up to but excluding $1518. Both exits leave byte A and word X.
```

### 03:C00F

Initialize an allocated child using the caller's scratch values.

```asm
; Source    M   X   Instruction       Interpretation
03:C00F   8  16   BNE $03:C041      ; Z clear means no free slot. Skip every child write.
03:C011   8  16   INC $0000,X       ; Activate the selected slot.
03:C014   8  16   LDA #$1F
03:C016   8  16   STA $000A,X       ; All roles use projectile ID $1F.
03:C019   8  16   LDA $0000
03:C01C   8  16   STA $000B,X       ; Copy the subtype from absolute $0000.
03:C01F   8  16   LDA $0006
03:C022   8  16   STA $0011,X       ; Pass scratch $0006 as the child's flags.
03:C025   8  16   REP #$20
03:C027  16  16   LDA $0002         ; Read the signed relative X word.
03:C02A  16  16   BIT $10
03:C02C  16  16   BVC $03:C032      ; The body's facing selects the sign through bit 6 of +$11.
03:C02E  16  16   EOR #$FFFF        ; Negate the relative word for a right-facing body.
03:C031  16  16   INC A
03:C032  16  16   CLC
03:C033  16  16   ADC $05
03:C035  16  16   STA $0005,X       ; Store the resulting integer X.
03:C038  16  16   LDA $08
03:C03A  16  16   CLC
03:C03B  16  16   ADC $0004
03:C03E  16  16   STA $0008,X       ; Store integer Y plus the offset at $0004. No fraction or parent link is copied in this helper.
```

### 03:C041

Restore the requester's status on both outcomes.

```asm
; Source    M   X   Instruction       Interpretation
03:C041  16  16   PLP               ; Success arrives with word registers. Failure arrives with byte A and word X. PLP restores the caller's flags, including the previous Z bit.
```

### 03:C042

Return to the action that consumed the request.

```asm
; Source    M   X   Instruction       Interpretation
03:C042   8   8   RTS               ; The reviewed body callers use byte widths. RTS itself is independent of the restored flags.
```

### 03:C043

Attempt one debris allocation.

```asm
; Source    M   X   Instruction       Interpretation
03:C043   8   8   PHP               ; Save caller flags.
03:C044   8   8   SEP #$20
03:C046   8   8   JSL $00DA97       ; $00:DA97 checks forty $20-byte effect slots in [$1818,$1D18). It returns byte A and word X.
```

### 03:C04A

Draw two debris velocities only after successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
03:C04A   8  16   BNE $03:C0A3      ; Failure consumes neither random value.
03:C04C   8  16   INC $0000,X       ; Activate the selected small slot.
03:C04F   8  16   LDA #$37
03:C051   8  16   STA $000A,X       ; Set the effect ID to $37.
03:C054   8  16   LDA #$10
03:C056   8  16   STA $000B,X       ; Select subtype $10.
03:C059   8  16   LDA $11
03:C05B   8  16   CLC
03:C05C   8  16   ADC #$04
03:C05E   8  16   INC A
03:C05F   8  16   STA $0011,X       ; Store the body attribute byte plus five modulo 256.
03:C062   8  16   STZ $000C,X       ; Clear one byte at child +$0C.
03:C065   8  16   REP #$20
03:C067  16  16   JSL $08CB42       ; Call the status-preserving random service with word A and word indices.
03:C06B  16  16   AND #$03FF        ; Horizontal magnitude uses ten accumulator bits.
03:C06E  16  16   LDY #$FFDD        ; The signed spawn offset starts at minus 35.
03:C071  16  16   BIT $10
03:C073  16  16   BVC $03:C07C      ; When facing left, keep the positive horizontal magnitude.
03:C075  16  16   EOR #$FFFF        ; Otherwise negate speed and select plus 35 for the offset.
03:C078  16  16   INC A
03:C079  16  16   LDY #$0023
03:C07C  16  16   STA $001A,X       ; Store horizontal velocity.
03:C07F  16  16   TYA
03:C080  16  16   CLC
03:C081  16  16   ADC $05
03:C083  16  16   STA $0005,X       ; Place integer X beside the body.
03:C086  16  16   LDA $08
03:C088  16  16   STA $0008,X       ; Copy integer Y.
03:C08B  16  16   JSL $08CB42       ; Request a second accumulator word.
03:C08F  16  16   AND #$07FF
03:C092  16  16   SEC
03:C093  16  16   SBC #$0400        ; Subtract 1024 from eleven random bits for a range of -1024 through 1023.
03:C096  16  16   STA $001C,X       ; Store the upward component.
03:C099  16  16   SEP #$20
03:C09B   8  16   STZ $001F,X       ; Clear the high acceleration byte.
03:C09E   8  16   LDA #$40
03:C0A0   8  16   STA $001E,X       ; Set gravity 64.
03:C0A3   8  16   PLP               ; Both exits restore the caller's original status.
```

### 03:C0A4

Return from the debris request.

```asm
; Source    M   X   Instruction       Interpretation
03:C0A4   8   8   RTS               ; The grind caller resumes in byte mode.
```

### 03:C0A5

Pin the captive player to the body.

```asm
; Source    M   X   Instruction       Interpretation
03:C0A5   8   8   REP #$20
03:C0A7  16   8   LDA $05
03:C0A9  16   8   STA $09DD         ; Copy integer body X to the player.
03:C0AC  16   8   LDA $08
03:C0AE  16   8   CLC
03:C0AF  16   8   ADC #$FFE6        ; Add -26 pixels.
03:C0B2  16   8   STA $09E0         ; Write integer player Y, retaining both player fraction bytes.
03:C0B5  16   8   SEP #$20          ; Return to byte A.
03:C0B7   8   8   RTS
```

### 03:C0B8

Supplement terrain with the arena floor.

```asm
; Source    M   X   Instruction       Interpretation
03:C0B8   8   8   JSL $08CD5E       ; Resolve terrain first. The wrapper saves the status and direct page.
03:C0BC   8   8   REP #$20
03:C0BE  16   8   LDA $1E60
03:C0C1  16   8   CLC
03:C0C2  16   8   ADC #$00B5        ; The threshold is the current camera top plus 181 pixels.
03:C0C5  16   8   CMP $08           ; Subtract integer body Y for the comparison.
03:C0C7  16   8   SEP #$20          ; Restore byte A without modifying N.
03:C0C9   8   8   BPL $03:C0CF      ; Nonnegative difference, including equality, keeps the terrain flags as returned.
03:C0CB   8   8   LDA #$04
03:C0CD   8   8   TSB $2B           ; A negative difference adds the floor bit while preserving other reports.
03:C0CF   8   8   RTS
```

### 03:C0D0

Correct facing only when required.

```asm
; Source    M   X   Instruction       Interpretation
03:C0D0   8   8   PHP               ; Save status before the facing service.
03:C0D1   8   8   SEP #$30
03:C0D3   8   8   JSL $08F625       ; The facing predicate returns carry after restoring its own status.
03:C0D7   8   8   BCS $03:C0DF      ; Carry set skips the toggle.
03:C0D9   8   8   LDA $11
03:C0DB   8   8   EOR #$40          ; Flip bit 6.
03:C0DD   8   8   STA $11           ; Store the updated flags.
03:C0DF   8   8   PLP               ; Restore caller status.
```

### 03:C0E0

Return from the facing helper.

```asm
; Source    M   X   Instruction       Interpretation
03:C0E0   8   8   RTS               ; The reviewed callers use byte registers.
```

### 03:C0E1

Patch one wall cell and request a display update.

```asm
; Source    M   X   Instruction       Interpretation
03:C0E1   8   8   PHP               ; Save flags and the boss direct page.
03:C0E2   8   8   PHD
03:C0E3   8   8   REP #$30
03:C0E5  16  16   STZ $0008         ; Select the first word of the row by default.
03:C0E8  16  16   LDA #$FFD8        ; Probe the map edit at X minus 40, distinct from the 37-pixel collision test.
03:C0EB  16  16   BIT $10
03:C0ED  16  16   BVC $03:C0F8      ; Right-facing uses the second word and positive offset.
03:C0EF  16  16   LDA #$0002
03:C0F2  16  16   STA $0008         ; Set the within-row offset to two.
03:C0F5  16  16   LDA #$0028
03:C0F8  16  16   CLC
03:C0F9  16  16   ADC $05
03:C0FB  16  16   STA $0000         ; Publish the target world X.
03:C0FE  16  16   LDA $08
03:C100  16  16   STA $0002         ; Use the current whole Y.
03:C103  16  16   LDA #$0000
03:C106  16  16   TCD               ; Switch the direct page to zero for the map helper.
03:C107  16  16   JSL $08CC28       ; Resolve the map byte offset in X with word registers.
03:C10B  16  16   LDA $7E2800,X
03:C10F  16  16   STA $0006         ; Keep the old map word in scratch $0006.
03:C112  16  16   LDA $0002
03:C115  16  16   SEC
03:C116  16  16   SBC $1E60         ; Subtract camera top from the sample Y.
03:C119  16  16   SBC #$0010        ; Subtract 16 while retaining the preceding borrow. Ordinary in-room Y has no borrow.
03:C11C  16  16   AND #$FFF0        ; Round down to a 16-pixel row.
03:C11F  16  16   LSR A
03:C120  16  16   LSR A
03:C121  16  16   CLC
03:C122  16  16   ADC $0008         ; After two shifts, add the selected side to the four-byte row offset.
03:C125  16  16   STA $0004
03:C128  16  16   LDA $1FAD
03:C12B  16  16   AND #$00FF
03:C12E  16  16   CMP #$0008        ; Test the stage byte.
03:C131  16  16   BEQ $03:C13D      ; Stage eight uses the first table.
03:C133  16  16   LDA #$002C
03:C136  16  16   CLC
03:C137  16  16   ADC $0004         ; Other stages add $2C bytes, selecting the second eleven-row table.
03:C13A  16  16   STA $0004
03:C13D  16  16   LDY $0004         ; Use the computed word offset directly. No local range clamp appears.
03:C140  16  16   LDA $D3EC,Y       ; Read the replacement from the inherited bank at $D3EC plus Y.
03:C143  16  16   STA $7E2800,X     ; Commit the world map before any visibility filtering.
03:C147  16  16   JSL $00B69A       ; Submit the display update for the scratch coordinates. The service restores widths.
03:C14B  16  16   SEP #$30
03:C14D   8   8   PLD               ; Restore the boss slot as direct page.
03:C14E   8   8   PLP               ; Restore caller status.
```

### 03:C14F

Return to the grind phase.

```asm
; Source    M   X   Instruction       Interpretation
03:C14F   8   8   RTS               ; Resume the same pass after the wall edit.
```

### 03:C150

Alternate guard attributes using global tick parity.

```asm
; Source    M   X   Instruction       Interpretation
03:C150   8   8   LDA $09CC
03:C153   8   8   AND #$01
03:C155   8   8   BEQ $03:C15D      ; Even ticks leave the saved mask unchanged.
03:C157   8   8   LDA $36
03:C159   8   8   EOR #$02          ; Toggle bit 1 on odd ticks.
03:C15B   8   8   STA $36           ; Save for the next attribute merge.
03:C15D   8   8   RTS
```

### 03:C15E

Create splashes only when the sampled side changes.

```asm
; Source    M   X   Instruction       Interpretation
03:C15E   8   8   LDA $3C
03:C160   8   8   STA $3D           ; Remember the preceding below-surface byte.
03:C162   8   8   STZ $3C           ; Clear the new state before sampling.
03:C164   8   8   JSR $C18D         ; Compute carry from the low-byte comparison.
03:C167   8   8   BCS $03:C16B      ; Carry set includes equality with the surface.
03:C169   8   8   INC $3C           ; Otherwise the boss is below the sampled surface.
03:C16B   8   8   LDA $3C
03:C16D   8   8   CMP $3D
03:C16F   8   8   BEQ $03:C18C      ; No change suppresses the splash request.
03:C171   8   8   LDA #$14
03:C173   8   8   JSL $00851E
03:C177   8   8   STZ $0000
03:C17A   8   8   REP #$20          ; Set word A before clearing both displacement words.
03:C17C  16   8   STZ $0002
03:C17F  16   8   STZ $0004
03:C182  16   8   SEP #$20
03:C184   8   8   LDA $11
03:C186   8   8   STA $0006         ; Pass the body attributes.
03:C189   8   8   JSR $C008         ; Request a stationary child on either direction of crossing.
03:C18C   8   8   RTS
```

### 03:C18D

Sample the arena ring with byte arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
03:C18D   8   8   LDX $05           ; Read the low byte of integer X in byte index mode.
03:C18F   8   8   LDY $08           ; Only the low byte of integer Y is used.
03:C191   8   8   STY $0000
03:C194   8   8   TXA
03:C195   8   8   LSR A             ; Divide the X byte by two.
03:C196   8   8   CLC
03:C197   8   8   ADC $1F57         ; Add the current ring start.
03:C19A   8   8   AND #$7F          ; Wrap the sample index to 0 through 127.
03:C19C   8   8   TAX
03:C19D   8   8   CLC
03:C19E   8   8   LDA $6B00,X       ; Read the mapped byte at DB:$6B00 plus X.
03:C1A1   8   8   ADC #$00
03:C1A3   8   8   CLC
03:C1A4   8   8   ADC #$C0          ; Bias by 192 modulo 256.
03:C1A6   8   8   STA $0002         ; Cache the low surface byte.
03:C1A9   8   8   SEC
03:C1AA   8   8   SBC $0000         ; Carry is set if the biased sample is at least the boss's low Y byte.
03:C1AD   8   8   RTS
```

### 03:C1AE

Restore normal attributes after a drill or interruption.

```asm
; Source    M   X   Instruction       Interpretation
03:C1AE   8   8   LDA $7F8262
03:C1B2   8   8   STA $18           ; Restore the normal resource attribute.
03:C1B4   8   8   LDA $11
03:C1B6   8   8   AND #$C0          ; Retain orientation bits 6 and 7.
03:C1B8   8   8   ORA $7F8362
03:C1BC   8   8   STA $11           ; Merge the normal attribute source.
03:C1BE   8   8   LDA #$62
03:C1C0   8   8   STA $10           ; Restore selector $62.
03:C1C2   8   8   LDA #$61
03:C1C4   8   8   STA $16           ; Restore assembly $61.
03:C1C6   8   8   RTS
```

### 03:C1C7

Advance the current program.

```asm
; Source    M   X   Instruction       Interpretation
03:C1C7   8   8   JSL $08C673       ; $08:C673 saves bank and status. Its return at $08:C6D8 restores both.
03:C1CB   8   8   RTS
```

### 03:C1CC

Release a living player.

```asm
; Source    M   X   Instruction       Interpretation
03:C1CC   8   8   LDA $09FF
03:C1CF   8   8   AND #$7F          ; Ignore the health flag bit.
03:C1D1   8   8   BEQ $03:C1D7      ; Zero health bypasses the release service.
03:C1D3   8   8   JSL $08DC3C       ; Invoke the shared player release path.
03:C1D7   8   8   RTS
```

### 80:D221

Resolve the type 3 enemy slot.

```asm
; Source    M   X   Instruction       Interpretation
80:D221   8   8   LDA $0A           ; The ordinary and restricted paths use a byte ID at +$0A and byte indices.
80:D223   8   8   ASL A             ; ID $3C becomes byte offset $78.
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Program-bank word at $FB8E plus $78 selects the bridge.
```

### 80:FD86

Enter the body across banks.

```asm
; Source    M   X   Instruction       Interpretation
80:FD86   8   8   JSL $03B65D       ; Call the bank $03 body for ID $3C.
80:FD8A   8   8   RTS               ; The bridge returns to the enclosing enemy loop. RTS is independent of return widths.
```

## Sources

- `docs/bosses/X2.md`
- `docs/bosses/review/X2-WheelGator.md`
- `docs/bosses/review/wheel-gator/README.md`
- `MegaEDXCore/Research/mmx2-wheel-gator.json`
- `XSharp.Bosses.X2/Module.cs`
- `XSharp.Bosses.X2/Controllers/WheelGatorControl.cs`
- `docs/bosses/review/wheel-gator/Timing.md`
- `docs/bosses/review/wheel-gator/Arena.md`
- `docs/bosses/review/wheel-gator/Contact.md`
- `docs/bosses/review/wheel-gator/Children.md`
- `XSharp.Bosses.X2/Controllers/WheelGatorProjectile.cs`
- `XSharp.Bosses.X2/WheelGatorShot.cs`
- `tools/parity/test_x2_gator_wave.py`
- `tools/parity/test_x2_gator_capture.py`
- `tools/parity/test_x2_gator_surf.py`
- `tools/parity/native_gator_surf.py`
- `XSharp.Bosses.X2/WheelGator.cs`

## Open questions

- X2BossesModule restricts both the body and the arena to variant zero in stage 8. WheelGatorControl has a Rematch input, but that does not establish admission through the stage 12 teleporter. Only both source tuples and the ROM branch are confirmed here.
- The usual data bank $06 is supported by setup at $00:8038..803B and the matching descriptor, decision and wall table receipts. The body does not reselect DB for these tables. Direct-page coordinates preserve existing fraction bytes. The managed entry assigns whole-pixel positions. Both fractions are zero in $0D58 from allocation at t202 through the last busy pass at 360 on the measured CP3 route. The route cannot distinguish these initializations for a reused slot with nonzero fractions.
- test_x2_gator_wave.py follows stage 08 CP3 from the input sequence in x2-pool-f59a-07. The arena in $0D18 precedes the body in $0D58. The body tests readiness on t203..349 and posts the loader on 349, immediately after $01:E187 and the arena update. In the task model, $00:AD38 receives twelve ready polls and processes records 98 and 99. It shares the actor memory and returns between gameplay turns 360 and 361. $03:B6BB observes eleven busy passes and then starts motion on 361. The managed actor uses resident resources. A full scheduler or hardware loading time is not inferred.
- The effect of the alternate-row scratch store at $03:B8AB on any other routine is unknown. For the t1133 variants scratch $0006 contributes $02. Other callers and the possibility of alternate orientation bits are unmeasured.
- At t361 the actor has X=4024, Y=1512+64/256 and upward speed 1984. For the first 54 airborne visits n=1..54 the Y position in subpixels is 1520*256 - 2048*n + 32*n*(n+1). Speed reaches zero on 392 and changes sign on 393. On 415 the body lands at Y=1465. HP first rises on 475, reaches 32 on 537 and stays there through release on 539. $03:B7DD starts on 540 and sets $1F53 after the arena turn. See x2-wheel-gator for the measured pulse and the separate door and switch comparisons. $03:C008 is reached at 361, 367, 415 and 562 before the t680 input fork. Child outcomes, capture, rematch and full battle behavior remain separate questions.
- test_x2_gator_capture.py extends the unmodified pad sequence after the first pulse without a shoulder edge. $03:B9DE (headerless 0x01B9DE) branches at t1132. Neutral play gives the first mouth overlap and capture at t1135. $03:C0A5 pins player X to the body and Y to body Y minus 26. The bite timer starts at 80 on t1225, then reloads 64 after damage. From the same machine state, alternating Right and Left for 36 passes releases at t1276 and retries at t1371. Separate prepared controls check the wall threshold, $CFF0 input mask, word increment and unsigned retry boundary.
- Hold Left on t1100..1132 and Jump on t1110..1132 to select the lure. The player is within the inclusive camera Y+160 limit with a wall bit on the wave completion pass. $03:BC33 requests at (4024,1745) and enters the 112-call wait. Keeping Left alone on t1133 changes the transfer cursor before the next projectile visit. x2-pool-fa37-1f and native_gator_surf.py document the early cull and managed controls.
- WheelGatorControl uses the same 80 and 64 timers, 38 refresh point, 36 edge threshold and retry arithmetic. WheelGator.EscapeButtons combines physical transitions into broad masks. The tests check the native edge stream through the actual player update. Equivalent capture ownership, game-over and simultaneous weapon interactions in the complete host still need verification.

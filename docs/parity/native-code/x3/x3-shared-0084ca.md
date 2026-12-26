# X3 — Stage requests through $00:84CA and the direct-page wrapper

USA X3 SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The five assigned near callers all use M8 X8 in bank $00. $84CA accepts request A and optional fallback X, relies on DB=$06 and uses the current direct page as scratch. Bits zero or one of $1FB2 suppress the entire request. Otherwise the routine walks a byte-offset control record. A nonzero primary always runs its prerequisites then the final transfer, even when the primary matches $7E:FFFD. Only a zero header compares X with the cache and may append $FB with parameter zero. Every assigned request tested has a nonzero primary. The near service has path-dependent return flags. The $84BC long wrapper preserves D and processor status, without saving A, X or Y. The stage callers commit or continue their setup without treating carry as success.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | +$1FB2 | 1 | Gate. Either low bit inhibits $84CA. Higher bits, including the $C0 mask set by another caller, do not participate. | `00:84CD`, `00:822A`, `00:8236`, `00:88CC`, `00:8D18`, `00:8DFC`, `03:B34F` |
| WRAM bank $7E | +$FFFD | 1 | Primary ID cache. Seeded to $FF. Equality suppresses the direct transfer only for a zero primary that substitutes X. | `00:8260`, `00:84E8`, `00:84F2`, `00:853C`, `00:8548` |
| WRAM bank $7E | +$FFFE | 1 | Acknowledgement byte sampled once before waiting. A completed transfer stores one. | `00:840C`, `00:84B7` |
| WRAM bank $7E | +$FFFF | 1 | Nonzero bypasses the three initial transfer calls. | `00:8239`, `00:824A` |
| WRAM bank $7E | +$FFCA | 1 | Saved command read before the optional $11 request. | `00:830C` |
| Task direct page $0000 | +$00 | 2 | Scratch word for a masked ID. The earlier milestone check used the same bytes as ownership mask and count. | `00:83DC`, `00:83DF`, `00:A49D`, `00:A49F` |
| Task direct page $0000 | +$02 | 1 | Transfer command byte. $F9 precedes the primary $FA. | `00:83D5`, `00:8415` |
| Task direct page $0000 | +$04 | 1 | Low byte of the parameter saved by the $851B variant. | `00:8523`, `00:8540`, `00:854E` |
| Task direct page $0000 | +$10 | 3 | Long scratch base. The word remains $8000. Y rolls at $8000 and advances the bank. | `00:83ED`, `00:83F8`, `00:8435`, `00:843D`, `00:846A`, `00:8497` |
| Control data bank $06 | +$8077 | 1 | Lookup base indexed by the request byte. The result is an unsigned byte offset relative to $8087. The base itself is not the first confirmed application entry. | `00:84DA`, `00:852E` |
| Control data bank $06 | +$8087 | 1 | Control record header at the resolved offset. Zero causes an X fallback. | `00:84DE`, `00:8532` |
| Control data bank $06 | +$8088 | 1 | First prerequisite byte at the resolved offset. Variable-length list ends at $FF. | `00:84FD` |
| Control data bank $06 | +$890B | 15 | Stage-indexed request bytes verified at offsets $00 through $0E. Stage five uses $2B. The direct read at $8917 accesses offset twelve. | `00:9B9B`, `00:A00C`, `03:B35D`, `04:D8E1` |
| Transfer descriptor bank $09 | +$8000 | 3 | Three-byte descriptor stride indexed by the original ID. First word contributes 15 cursor bits and the third byte is relative to bank nine. | `00:83E2`, `00:83F1` |
| Low WRAM | +$09A2 | 32 | Sixteen command and parameter pairs. Starting a nonzero transfer clears all 32 bytes. | `00:8400`, `00:8580`, `00:8584` |
| Low WRAM | +$09D3 | 1 | Producer offset. The writer advances by two modulo 32 without checking consumer position. | `00:8406`, `00:857D`, `00:858C` |
| Low WRAM | +$09D4 | 1 | Consumer offset reset with the producer on a nonzero transfer. | `00:8409` |
| CPU port mirror | +$2140 | 2 | Command and handshake pair, accessed as separate bytes or as a word. | `00:8422`, `00:842A`, `00:8458`, `00:84A3`, `00:84A9`, `00:84AC` |
| CPU port mirror | +$2142 | 2 | First port is polled for the expected byte. Control setup later writes the two bytes separately. | `00:8410`, `00:848E`, `00:849A` |
| Low WRAM | +$1FAE | 1 | Stage byte. The indexed callers consume it before service scratch is reused. | `00:9149`, `00:9B98`, `00:A009`, `00:A0B8`, `00:A578`, `00:A590` |
| Low WRAM | +$1FAF | 1 | Progress. Value five redirects the first check. The all-eight branch requires zero. | `00:9DD8`, `00:9DF8` |
| Low WRAM | +$1FB0 | 1 | Milestone bits six and seven. Updated after the setup calls regardless of request suppression. | `00:9DEC`, `00:9DFD`, `00:9E1C`, `00:9E2E` |
| Low WRAM | +$1FB5 | 1 | Selected checkpoint for the stage-loading continuation. | `00:9151`, `00:A0BE`, `00:A57D`, `00:A595` |
| Low WRAM | +$1FBC | 15 | Eight ownership bytes at even offsets zero through fourteen. Test bit six in each. | `00:A4A5`, `03:8069` |
| Low WRAM | +$1FDB | 1 | Marker nine is consumed before the alternate stage-indexed request. | `00:9FFF`, `00:A006` |
| Task direct page $0000 | +$D2 | 1 | Primary task phase. Two is set before the normal stage request. | `00:9B94`, `00:9E07` |
| Task direct page $0000 | +$D3 | 1 | Subphase byte or even dispatch offset, depending on the task. | `00:9B96`, `00:9E21`, `00:9E33`, `00:A0A5`, `00:A0B6`, `00:A0D4` |
| Task direct page $0000 | +$D6 | 2 | Countdown in the low byte, reused as a word camera target after setup. | `00:9B67`, `00:9B72`, `00:A0CB`, `00:A0CE`, `00:A0D8`, `00:A565` |
| Task direct page $0000 | +$E0 | 2 | Saved stage and checkpoint before the timed transition. | `00:A0BB`, `00:A0C1` |
| Low WRAM | +$1E60 | 2 | Working vertical camera position. | `00:9B5E`, `00:9B74`, `00:9FEA`, `00:A562`, `00:A56B` |
| Low WRAM | +$1E7C | 2 | Companion vertical coordinate. | `00:9B77`, `00:9FFA`, `00:A572` |
| Stage selector direct page | +$29 | 1 | Cursor selected around the long-call wrapper. | `00:C2CA`, `00:C2DC` |
| Stage selector direct page | +$2C | 1 | Ownership count relative to the caller's D. The long wrapper selects scratch D zero temporarily. | `03:8073` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:A0AA` | `B4 A0` | `00` | `00:A0B4` | `00:A0A7` | Byte offset $00. Save the live stage and seed the delay. |
| `00:A0AC` | `CE A0` | `00` | `00:A0CE` | `00:A0A7` | Byte offset $02. Issue the timed request once. |
| `00:A0AE` | `E6 A0` | `00` | `00:A0E6` | `00:A0A7` | Byte offset $04. Camera phase after request $2C. |
| `00:A0B0` | `2A A1` | `00` | `00:A12A` | `00:A0A7` | Byte offset $06. Wait for the transition nibble. |
| `00:A0B2` | `44 A1` | `00` | `00:A144` | `00:A0A7` | Byte offset $08. External continuation in program bank $00. |
| `00:84E5` | `FD 84` | `00` | `00:84FD` | `00:84E4` | Walk from the following byte. |
| `00:84E9` | `FD FF 7E` | encoded | `7E:FFFD` | `00:84E8` | Write the primary or alternate ID before attempting the final transfer. |
| `00:84EF` | `D5 83` | `00` | `00:83D5` | `00:84EE` | Tail jump to the transfer routine. Its RTS consumes the caller's return. |
| `00:84F3` | `FD FF 7E` | encoded | `7E:FFFD` | `00:84F2` | Compare the alternate ID with the long WRAM cache. |
| `00:84FB` | `79 85` | `00` | `00:8579` | `00:84FA` | Append a zero parameter and return through the queue writer. Carry remains set from equality. |
| `00:8508` | `D5 83` | `00` | `00:83D5` | `00:8507` | Wait for this transfer before processing the next ID. |
| `00:84C5` | `CA 84` | `00` | `00:84CA` | `00:84C4` | Enter the near service with M16 and the original index width. |
| `00:8539` | `FD 84` | `00` | `00:84FD` | `00:8538` | Nonzero visits the same prerequisite list. |
| `00:853D` | `FD FF 7E` | encoded | `7E:FFFD` | `00:853C` | Update the cache before queuing. |
| `00:8545` | `7D 85` | `00` | `00:857D` | `00:8544` | Send $F5 through the parameter-preserving queue entry. |
| `00:8549` | `FD FF 7E` | encoded | `7E:FFFD` | `00:8548` | Compare against the same cache. |
| `00:8553` | `7D 85` | `00` | `00:857D` | `00:8552` | Both routes queue $F5 using the saved parameter. |
| `00:83E3` | `00 80 09` | encoded | `09:8000` | `00:83E2` | Read the offset word of the indexed descriptor. |
| `00:83F2` | `02 80 09` | encoded | `09:8002` | `00:83F1` | Read the bank displacement in the third descriptor byte. |
| `00:840D` | `FE FF 7E` | encoded | `7E:FFFE` | `00:840C` | Load the expected handshake byte once. |
| `00:8420` | `F5 80` | `00` | `00:80F5` | `00:841F` | Other values take the separate fallback at $80F5. |
| `00:84B8` | `FE FF 7E` | encoded | `7E:FFFE` | `00:84B7` | Publish expected acknowledgement one. |
| `00:823A` | `FF FF 7E` | encoded | `7E:FFFF` | `00:8239` | Check the long WRAM initialization byte. |
| `00:8240` | `D5 83` | `00` | `00:83D5` | `00:823F` | A zero ID skips the initial queue clear and command test. |
| `00:8245` | `C7 FF 7E` | encoded | `7E:FFC7` | `00:8244` | Clear the companion initialization byte. |
| `00:824B` | `FF FF 7E` | encoded | `7E:FFFF` | `00:824A` | Mark the initialization complete. |
| `00:8251` | `D5 83` | `00` | `00:83D5` | `00:8250` | Transfer ID one with command $F9. |
| `00:8258` | `D5 83` | `00` | `00:83D5` | `00:8257` | Transfer ID two with the same command. |
| `00:825D` | `FC FF 7E` | encoded | `7E:FFFC` | `00:825C` | Seed the preceding byte with $FF. |
| `00:8261` | `FD FF 7E` | encoded | `7E:FFFD` | `00:8260` | Seed the primary cache with $FF. |
| `00:8265` | `41 86` | `00` | `00:8641` | `00:8264` | Continue regardless of whether initialization ran. |
| `00:8268` | `67 85` | `00` | `00:8567` | `00:8267` | Queue the following command. |
| `00:830D` | `CA FF 7E` | encoded | `7E:FFCA` | `00:830C` | Load the saved command byte. |
| `00:8311` | `79 85` | `00` | `00:8579` | `00:8310` | Queue with zero parameter. |
| `00:8314` | `62 81` | `00` | `00:8162` | `00:8313` | Yield before examining the gate. |
| `00:8320` | `CA 84` | `00` | `00:84CA` | `00:831F` | Request $11. Even here the inner gate separately tests bit one. |
| `00:8325` | `5B 85` | `00` | `00:855B` | `00:8324` | Queue the next command with parameter $FF. |
| `00:832A` | `6E 81` | `00` | `00:816E` | `00:8329` | Schedule a 30-count delay. |
| `00:88D2` | `79 85` | `00` | `00:8579` | `00:88D1` | Queue the next command without passing through $84CA. |
| `00:897D` | `7C 8B` | `00` | `00:8B7C` | `00:897C` | Run setup. |
| `00:8988` | `79 88 00` | encoded | `00:8879` | `00:8987` | Run the long setup helper. |
| `00:898C` | `43 90` | `00` | `00:9043` | `00:898B` | Prepare the next phase. |
| `00:8991` | `CA 84` | `00` | `00:84CA` | `00:8990` | Request $1C. Its primary record has three prerequisites. |
| `00:8994` | `74 DA 04` | encoded | `04:DA74` | `00:8993` | Continue through the shared services without testing the returned flags. |
| `00:8998` | `21 83 07` | encoded | `07:8321` | `00:8997` | Run the first bank-$07 step. |
| `00:899C` | `63 83 07` | encoded | `07:8363` | `00:899B` | Run the second bank-$07 step. |
| `00:89A0` | `6B DA 04` | encoded | `04:DA6B` | `00:899F` | Resume bank-$04 processing. |
| `00:89A4` | `65 DA 04` | encoded | `04:DA65` | `00:89A3` | Finish this setup pass. |
| `00:9147` | `2B A5` | `00` | `00:A52B` | `00:9146` | Prepare the stage. |
| `00:9155` | `4F A5` | `00` | `00:A54F` | `00:9154` | Finish loading and shift the camera before requesting the transition. |
| `00:915A` | `CA 84` | `00` | `00:84CA` | `00:9159` | Near call uses program bank $00, even though DB is $06. |
| `00:915D` | `71 95` | `00` | `00:9571` | `00:915C` | Proceed directly to post-load setup without a return test. |
| `00:9160` | `BD 95` | `00` | `00:95BD` | `00:915F` | Run the remaining setup step. |
| `00:9B70` | `3A DE` | `00` | `00:DE3A` | `00:9B6F` | Continue outside this controller. |
| `00:9B7D` | `A6 DB 04` | encoded | `04:DBA6` | `00:9B7C` | Rebuild player capacity. |
| `00:9B86` | `CC E5 00` | encoded | `00:E5CC` | `00:9B85` | Apply the checkpoint to the player. |
| `00:9B9F` | `CA 84` | `00` | `00:84CA` | `00:9B9E` | JMP pushes no new return address. The near service returns to this routine's caller. All phase writes precede the request gate. |
| `00:9DE0` | `36 9E` | `00` | `00:9E36` | `00:9DDF` | Progress five takes the independent route. |
| `00:9DE3` | `9D A4` | `00` | `00:A49D` | `00:9DE2` | Build ownership mask and count. |
| `00:9DF4` | `9D A4` | `00` | `00:A49D` | `00:9DF3` | Recompute ownership. Z indicates a complete mask. |
| `00:9E03` | `EE EE` | `00` | `00:EEEE` | `00:9E02` | Default setup runs without either request. |
| `00:9E0D` | `CA 84` | `00` | `00:84CA` | `00:9E0C` | Call before the temporary stage setup. |
| `00:9E10` | `8E A5` | `00` | `00:A58E` | `00:9E0F` | Continue to stage $0C checkpoint seven independent of the service result. |
| `00:9E15` | `7A B4` | `00` | `00:B47A` | `00:9E14` | Request the extra group. |
| `00:9E18` | `62 81` | `00` | `00:8162` | `00:9E17` | Synchronize. |
| `00:9E27` | `CA 84` | `00` | `00:84CA` | `00:9E26` | Call with byte A and byte indices. |
| `00:9E2A` | `78 A5` | `00` | `00:A578` | `00:9E29` | Continue to stage zero checkpoint three with no branch on carry or A. |
| `00:9F00` | `CA 84` | `00` | `00:84CA` | `00:9EFF` | Four prerequisites precede the primary transfer. |
| `00:9F0D` | `2B A5` | `00` | `00:A52B` | `00:9F0C` | Prepare stage resources. |
| `00:9F12` | `7A B4` | `00` | `00:B47A` | `00:9F11` | Request group ten. |
| `00:9F15` | `62 81` | `00` | `00:8162` | `00:9F14` | Synchronize. |
| `00:9F18` | `4F A5` | `00` | `00:A54F` | `00:9F17` | Continue with common checkpoint loading. |
| `00:A010` | `CA 84` | `00` | `00:84CA` | `00:A00F` | Enter the same near service by tail jump. |
| `00:A0C7` | `61 85` | `00` | `00:8561` | `00:A0C6` | Queue the preceding command with parameter two. |
| `00:A0E0` | `CA 84` | `00` | `00:84CA` | `00:A0DF` | Issue the request after the state changes. |
| `00:A0E3` | `78 A5` | `00` | `00:A578` | `00:A0E2` | Load stage zero checkpoint three even if the request was gated off. |
| `00:A550` | `5E DD` | `00` | `00:DD5E` | `00:A54F` | Reset the loading state. |
| `00:A553` | `C9 A1` | `00` | `00:A1C9` | `00:A552` | Load the selected checkpoint. |
| `00:A55E` | `62 81` | `00` | `00:8162` | `00:A55D` | Synchronize before the adjustment. |
| `00:A581` | `2B A5` | `00` | `00:A52B` | `00:A580` | Prepare the stage. |
| `00:A586` | `7A B4` | `00` | `00:B47A` | `00:A585` | Request group ten. |
| `00:A589` | `62 81` | `00` | `00:8162` | `00:A588` | Synchronize. |
| `00:A58C` | `4F A5` | `00` | `00:A54F` | `00:A58B` | Tail into common loading. |
| `00:A599` | `2B A5` | `00` | `00:A52B` | `00:A598` | Prepare the stage. |
| `00:A59E` | `7A B4` | `00` | `00:B47A` | `00:A59D` | Request group ten. |
| `00:A5A1` | `62 81` | `00` | `00:8162` | `00:A5A0` | Synchronize. |
| `00:A5A4` | `4F A5` | `00` | `00:A54F` | `00:A5A3` | Tail into common loading. |
| `00:C2CD` | `63 80 03` | encoded | `03:8063` | `00:C2CC` | Count acquired weapons in the current context. |
| `00:C2D5` | `BC 84 00` | encoded | `00:84BC` | `00:C2D4` | Request $1D through $00:84BC. That wrapper sets D to zero only for its near call. |
| `00:C2E1` | `BC 84 00` | encoded | `00:84BC` | `00:C2E0` | Request $23 through the same wrapper. |
| `04:D8E5` | `BC 84 00` | encoded | `00:84BC` | `04:D8E4` | Pass $29 through the wrapper without switching program banks manually. |
| `05:AA2C` | `BC 84 00` | encoded | `00:84BC` | `05:AA2B` | Use the same request $2C as $00:A0DF but through the wrapper. |
| `05:AA30` | `EF D1 04` | encoded | `04:D1EF` | `05:AA2F` | Unlock the player independently of the request outcome. |
| `05:AA34` | `28 D9 02` | encoded | `02:D928` | `05:AA33` | Release the caller's record. |
| `00:80F6` | `5E 7F 00` | encoded | `00:7F5E` | `00:80F5` | This path loops without returning a status. The $F9 and $FA cases above both bypass it. |
| `00:8526` | `2B 85` | `00` | `00:852B` | `00:8525` | The internal call enters $852B with M16. |
| `00:8D1C` | `69 86` | `00` | `00:8669` | `00:8D1B` | Continue through the task helper. |
| `00:8E0A` | `B9 81` | `00` | `00:81B9` | `00:8E09` | Process task offset $30. |
| `00:8E0F` | `B9 81` | `00` | `00:81B9` | `00:8E0E` | Process task offset $40. |
| `00:8E12` | `41 86` | `00` | `00:8641` | `00:8E11` | Continue with transition setup. |
| `03:B361` | `BC 84 00` | encoded | `00:84BC` | `03:B360` | Reach the wrapper with the upper flags already set. |
| `03:B370` | `EF D1 04` | encoded | `04:D1EF` | `03:B36F` | Tail transfer to player unlock. |
| `00:A0FA` | `3A DE` | `00` | `00:DE3A` | `00:A0F9` | Continue the ordinary transition. |
| `00:A10C` | `CC E5 00` | encoded | `00:E5CC` | `00:A10B` | Apply the checkpoint using player D. |
| `00:A128` | `69 86` | `00` | `00:8669` | `00:A127` | Continue through the task service. |
| `00:A13F` | `57 D9` | `00` | `00:D957` | `00:A13E` | Run the first transition helper. |
| `00:A142` | `59 DD` | `00` | `00:DD59` | `00:A141` | Continue through the second helper. |
| `00:84DB` | `77 80` | `06` | `06:8077` | `00:84DA` | Read a one-byte offset at DB:$8077 plus Y. Ordinary stage code uses DB=$06. |
| `00:84DF` | `87 80` | `06` | `06:8087` | `00:84DE` | Read the primary ID at DB:$8087 plus Y. |
| `00:84FE` | `88 80` | `06` | `06:8088` | `00:84FD` | Read one byte beyond the current header-relative offset. |
| `00:852F` | `77 80` | `06` | `06:8077` | `00:852E` | Resolve the same offset. |
| `00:8533` | `87 80` | `06` | `06:8087` | `00:8532` | Read the same primary. |
| `00:9B9C` | `0B 89` | `06` | `06:890B` | `00:9B9B` | Load from $06:890B plus X. Stage five yields request $2B. |
| `00:A00D` | `0B 89` | `06` | `06:890B` | `00:A00C` | Read the same stage request table. |
| `03:B35E` | `0B 89` | `06` | `06:890B` | `03:B35D` | Read the matching stage request from DB=$06. |
| `04:D8E2` | `17 89` | `06` | `06:8917` | `04:D8E1` | With DB=$06, $8917 is stage table element twelve, selecting $29. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:84CA

Gate a transition request

```asm
; Source    M   X   Instruction       Interpretation
00:84CA   8   8   SEP #$20          ; Near callers enter M8 X8. The long wrapper reaches the same SEP with M16 X8. In either case only low A is saved.
00:84CC   8   8   PHA               ; Push one byte, allowing the gate read to replace A.
00:84CD   8   8   LDA $1FB2         ; Read the global flags.
00:84D0   8   8   BIT #$03          ; The immediate BIT tests only bits zero and one. It leaves carry and overflow unchanged.
00:84D2   8   8   BEQ $00:84D6      ; Both bits must be clear.
00:84D4   8   8   PLA               ; Otherwise recover the request byte into A, setting N and Z from that byte.
00:84D5   8   8   RTS               ; Return with byte A, unchanged carry and overflow, and no change to X, Y, cache or queue.
```

### 00:84D6

Resolve the control record

```asm
; Source    M   X   Instruction       Interpretation
00:84D6   8   8   PLA               ; Recover the request.
00:84D7   8   8   SEP #$30          ; Force both widths to eight. This discards any high index bytes.
00:84D9   8   8   TAY               ; Y becomes the unsigned request.
00:84DA   8   8   LDA $8077,Y       ; Read a one-byte offset at DB:$8077 plus Y. Ordinary stage code uses DB=$06.
00:84DD   8   8   TAY               ; Replace Y with that offset.
00:84DE   8   8   LDA $8087,Y       ; Read the primary ID at DB:$8087 plus Y.
00:84E1   8   8   BEQ $00:84F1      ; Zero selects the X fallback. There is no general equality check for a nonzero ID.
00:84E3   8   8   PHA               ; Preserve the primary byte across the prerequisite walk.
00:84E4   8   8   JSR $84FD         ; Walk from the following byte.
00:84E7   8   8   PLA               ; Restore the primary, independent of the final transfer result.
00:84E8   8   8   STA $7EFFFD       ; Write the primary or alternate ID before attempting the final transfer.
00:84EC   8   8   LDY #$FA          ; Set the primary command to $FA.
00:84EE   8   8   JMP $83D5         ; Tail jump to the transfer routine. Its RTS consumes the caller's return.
```

### 00:84F1

Zero-primary fallback

```asm
; Source    M   X   Instruction       Interpretation
00:84F1   8   8   TXA               ; Use the low byte of incoming X. This branch has not called the transfer routine.
00:84F2   8   8   CMP $7EFFFD       ; Compare the alternate ID with the long WRAM cache.
00:84F6   8   8   BNE $00:84E8      ; A mismatch updates the cache and sends $FA without scanning prerequisites.
00:84F8   8   8   LDA #$FB          ; Equality requests $FB instead.
00:84FA   8   8   JMP $8579         ; Append a zero parameter and return through the queue writer. Carry remains set from equality.
```

### 00:84FD

Walk prerequisite IDs in order

```asm
; Source    M   X   Instruction       Interpretation
00:84FD   8   8   LDA $8088,Y       ; Read one byte beyond the current header-relative offset.
00:8500   8   8   CMP #$FF
00:8502   8   8   BEQ $00:850E      ; A sentinel $FF returns before issuing a command.
00:8504   8   8   PHY               ; Save the one-byte cursor, since the transfer changes Y.
00:8505   8   8   LDY #$F9          ; Select prerequisite command $F9.
00:8507   8   8   JSR $83D5         ; Wait for this transfer before processing the next ID.
00:850A   8   8   PLY               ; Recover the prior cursor.
00:850B   8   8   INY               ; Advance modulo 256. There is no separate length check.
00:850C   8   8   BRA $00:84FD      ; Repeat with DB unchanged.
```

### 00:850E

End the prerequisite list

```asm
; Source    M   X   Instruction       Interpretation
00:850E   8   8   RTS               ; The successful terminator comparison leaves C and Z set. The caller reloads the saved primary.
```

### 00:84BC

Long-call wrapper

```asm
; Source    M   X   Instruction       Interpretation
00:84BC   8   8   PHP               ; Save status before changing widths.
00:84BD   8   8   REP #$20          ; Widen A without modifying the request byte.
00:84BF  16   8   PHD               ; Preserve the caller's direct page.
00:84C0  16   8   PEA $0000
00:84C3  16   8   PLD               ; Set D to zero, leaving DB unchanged.
00:84C4  16   8   JSR $84CA         ; Enter the near service with M16 and the original index width.
```

### 00:84C7

Restore the wrapper context

```asm
; Source    M   X   Instruction       Interpretation
00:84C7   8   8   PLD               ; The near service returns with byte A. Recover the original direct page.
00:84C8   8   8   PLP               ; Restore flags and widths. Index contents changed by the accepted path are not saved.
```

### 00:84C9

Return to a long caller

```asm
; Source    M   X   Instruction       Interpretation
00:84C9   8   8   RTL               ; RTL uses the caller's saved program bank. The shown callers use byte widths.
```

### 00:852B

Adjacent parameterized request path

```asm
; Source    M   X   Instruction       Interpretation
00:852B  16   8   SEP #$30          ; The adjacent wrapper widens A before calling this routine. It normalizes both widths here without the $1FB2 gate.
00:852D   8   8   TAY
00:852E   8   8   LDA $8077,Y       ; Resolve the same offset.
00:8531   8   8   TAY
00:8532   8   8   LDA $8087,Y       ; Read the same primary.
00:8535   8   8   BEQ $00:8547      ; A zero primary uses X.
00:8537   8   8   PHA
00:8538   8   8   JSR $84FD         ; Nonzero visits the same prerequisite list.
00:853B   8   8   PLA
00:853C   8   8   STA $7EFFFD       ; Update the cache before queuing.
00:8540   8   8   LDY $04           ; Fetch a parameter from direct-page scratch.
00:8542   8   8   LDA #$F5
00:8544   8   8   JMP $857D         ; Send $F5 through the parameter-preserving queue entry.
```

### 00:8547

Parameterized fallback

```asm
; Source    M   X   Instruction       Interpretation
00:8547   8   8   TXA               ; Use X as the alternate ID.
00:8548   8   8   CMP $7EFFFD       ; Compare against the same cache.
00:854C   8   8   BNE $00:853C      ; A mismatch writes the cache. Equality skips the write.
00:854E   8   8   LDY $04
00:8550   8   8   LDA #$F5
00:8552   8   8   JMP $857D         ; Both routes queue $F5 using the saved parameter.
```

### 00:855B

Queue command $FE

```asm
; Source    M   X   Instruction       Interpretation
00:855B   8   8   SEP #$30
00:855D   8   8   LDA #$FE          ; Preserve the caller's parameter in Y.
00:855F   8   8   BRA $00:857D      ; Join the parameterized writer.
```

### 00:8561

Queue command $F6

```asm
; Source    M   X   Instruction       Interpretation
00:8561   8   8   SEP #$30
00:8563   8   8   LDA #$F6          ; Preserve Y for the preceding transition setup.
00:8565   8   8   BRA $00:857D      ; Use the same writer.
```

### 00:8567

Queue command $F0

```asm
; Source    M   X   Instruction       Interpretation
00:8567   8   8   SEP #$30
00:8569   8   8   LDA #$F0          ; Load the fixed command.
00:856B   8   8   BRA $00:857D      ; Use the same writer.
```

### 00:8579

Append a command and parameter

```asm
; Source    M   X   Instruction       Interpretation
00:8579   8   8   SEP #$30          ; Force byte widths.
00:857B   8   8   LDY #$00          ; Supply parameter zero to the $FB path.
00:857D   8   8   LDX $09D3         ; Read the producer offset directly, with no fullness check.
00:8580   8   8   STA $09A2,X       ; Store the command.
00:8583   8   8   TYA
00:8584   8   8   STA $09A3,X       ; Store its parameter in the adjacent byte.
00:8587   8   8   INX
00:8588   8   8   INX
00:8589   8   8   TXA               ; X holds old offset plus two before masking.
00:858A   8   8   AND #$1E          ; Keep even offsets modulo 32.
00:858C   8   8   STA $09D3         ; Publish after both writes. A holds the new offset, Z records wrap and carry is unchanged.
00:858F   8   8   RTS               ; Return to the original near caller.
```

### 00:83D5

Prepare a CPU-side transfer

```asm
; Source    M   X   Instruction       Interpretation
00:83D5   8   8   STY $02           ; Save Y as the command in direct-page scratch.
00:83D7   8   8   REP #$30          ; Use 16-bit A and indices.
00:83D9  16  16   AND #$00FF        ; Isolate the unsigned ID.
00:83DC  16  16   STA $00
00:83DE  16  16   ASL A             ; Doubling a masked byte clears carry in word mode.
00:83DF  16  16   ADC $00           ; Add the original byte to get three times the ID in binary mode.
00:83E1  16  16   TAX
00:83E2  16  16   LDA $098000,X     ; Read the offset word of the indexed descriptor.
00:83E6  16  16   AND #$7FFF        ; Keep the low 15 bits for Y.
00:83E9  16  16   TAY
00:83EA  16  16   LDA #$8000
00:83ED  16  16   STA $10           ; Set the base word to $8000.
00:83EF  16  16   SEP #$20
00:83F1   8  16   LDA $098002,X     ; Read the bank displacement in the third descriptor byte.
00:83F5   8  16   CLC
00:83F6   8  16   ADC #$09          ; Add the base bank $09.
00:83F8   8  16   STA $12           ; Store the bank beside the base word.
00:83FA   8  16   TXA               ; Transfer the low index byte to A.
00:83FB   8  16   BEQ $00:8425      ; Zero skips both queue reset and the initial wait. Three is odd, so this is equivalent to ID zero.
00:83FD   8  16   LDX #$001F        ; For nonzero IDs start at the last of 32 queue bytes.
00:8400   8  16   STZ $09A2,X       ; Clear the queue in descending order.
00:8403   8  16   DEX
00:8404   8  16   BPL $00:8400      ; Continue through offset zero.
00:8406   8  16   STZ $09D3         ; Reset both producer and consumer.
00:8409   8  16   STZ $09D4
00:840C   8  16   LDA $7EFFFE       ; Load the expected handshake byte once.
00:8410   8  16   CMP $2142
00:8413   8  16   BNE $00:8410      ; Poll until the CPU port agrees.
00:8415   8  16   LDA $02
00:8417   8  16   CMP #$F9
00:8419   8  16   BEQ $00:8422      ; Accept $F9.
00:841B   8  16   CMP #$FA
00:841D   8  16   BEQ $00:8422      ; Accept $FA.
00:841F   8  16   JMP $80F5         ; Other values take the separate fallback at $80F5.
```

### 00:8422

Start the handshake

```asm
; Source    M   X   Instruction       Interpretation
00:8422   8  16   STA $2140         ; Write the selected command.
00:8425   8  16   REP #$20          ; Check both port bytes as a word.
00:8427  16  16   LDA #$BBAA
00:842A  16  16   CMP $2140
00:842D  16  16   SEP #$20
00:842F   8  16   BNE $00:8415      ; Retry the command test until the ready word matches.
00:8431   8  16   LDA #$CC          ; Seed the acknowledgement token.
00:8433   8  16   BRA $00:8469      ; Process the first control header.
```

### 00:8435

Start a nonempty block

```asm
; Source    M   X   Instruction       Interpretation
00:8435   8  16   LDA [$10],Y       ; Read the next byte through the long scratch pointer.
00:8437   8  16   INY
00:8438   8  16   BPL $00:843F      ; Carry the cursor into the next bank on reaching $8000.
00:843A   8  16   LDY #$0000
00:843D   8  16   INC $12
00:843F   8  16   XBA               ; Move the byte into the hidden accumulator half.
00:8440   8  16   LDA #$00
00:8442   8  16   BRA $00:8456      ; Start with token zero.
```

### 00:8444

Advance a pending block

```asm
; Source    M   X   Instruction       Interpretation
00:8444   8  16   XBA
00:8445   8  16   LDA [$10],Y
00:8447   8  16   INY
00:8448   8  16   BPL $00:844F      ; A cursor crossing advances the scratch bank.
00:844A   8  16   LDY #$0000
00:844D   8  16   INC $12
00:844F   8  16   XBA
00:8450   8  16   CMP $2140
00:8453   8  16   BNE $00:8450      ; Wait for the previous token to be acknowledged.
00:8455   8  16   INC A             ; Advance the token in byte mode.
00:8456   8  16   REP #$20
00:8458  16  16   STA $2140         ; Send the pair as one word.
00:845B  16  16   SEP #$20
00:845D   8  16   DEX               ; Decrement the word counter.
00:845E   8  16   BNE $00:8444      ; Continue until the block is complete.
00:8460   8  16   CMP $2140
00:8463   8  16   BNE $00:8460      ; Wait for the final token.
00:8465   8  16   ADC #$03          ; Equality left carry set, so the initial addition advances by four.
00:8467   8  16   BEQ $00:8465      ; Repeat if the token would be zero.
```

### 00:8469

Process a transfer boundary

```asm
; Source    M   X   Instruction       Interpretation
00:8469   8  16   PHA               ; Save the current token.
00:846A   8  16   LDA [$10],Y
00:846C   8  16   XBA
00:846D   8  16   INY
00:846E   8  16   BPL $00:8475      ; Wrap the 15-bit cursor when needed.
00:8470   8  16   LDY #$0000
00:8473   8  16   INC $12
00:8475   8  16   LDA [$10],Y
00:8477   8  16   XBA
00:8478   8  16   TAX               ; Load the full block count into 16-bit X through the accumulator pair.
00:8479   8  16   INY
00:847A   8  16   BPL $00:8481      ; Test the cursor after the second read.
00:847C   8  16   LDY #$0000
00:847F   8  16   INC $12
00:8481   8  16   LDA [$10],Y
00:8483   8  16   XBA
00:8484   8  16   INY
00:8485   8  16   BPL $00:848C      ; Repeat after the third read.
00:8487   8  16   LDY #$0000
00:848A   8  16   INC $12
00:848C   8  16   LDA [$10],Y
00:848E   8  16   STA $2143
00:8491   8  16   INY
00:8492   8  16   BPL $00:8499      ; Repeat after the fourth read.
00:8494   8  16   LDY #$0000
00:8497   8  16   INC $12
00:8499   8  16   XBA
00:849A   8  16   STA $2142
00:849D   8  16   CPX #$0001        ; Set carry exactly when the block count is nonzero.
00:84A0   8  16   LDA #$00
00:84A2   8  16   ROL A             ; Rotate carry into zero, forming a byte flag and clearing carry.
00:84A3   8  16   STA $2141
00:84A6   8  16   ADC #$7F          ; In binary mode adding $7F sets V only for flag one.
00:84A8   8  16   PLA               ; Recover the saved token without changing V.
00:84A9   8  16   STA $2140
00:84AC   8  16   CMP $2140
00:84AF   8  16   BNE $00:84AC      ; Wait for equality. CMP sets carry and preserves V.
00:84B1   8  16   BVS $00:8435      ; Overflow means a nonempty block. Zero count instead ends the transfer.
00:84B3   8  16   SEP #$30          ; Both registers return to byte widths.
00:84B5   8   8   LDA #$01
00:84B7   8   8   STA $7EFFFE       ; Publish expected acknowledgement one.
00:84BB   8   8   RTS               ; Normal completion returns byte A=1, X=0, C=1, N=Z=V=0. Y holds only the low byte of the final cursor.
```

### 00:8036

Establish DB for stage data

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; Return to byte widths after the word copy.
00:8038   8   8   LDA #$06          ; Push bank $06.
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Install DB=$06. The program bank remains $00.
00:803C   8   8   LDX #$0B
00:803E   8   8   LDA $8075,X       ; The next indexed read already uses that data bank.
00:8041   8   8   STA $1FF3,X
00:8044   8   8   DEX
00:8045   8   8   BPL $00:803E
```

### 00:8226

Initialize gate and transfer state

```asm
; Source    M   X   Instruction       Interpretation
00:8226   8   8   SEP #$20
00:8228   8   8   LDA #$01
00:822A   8   8   TRB $1FB2         ; Clear bit zero before testing the input flag.
00:822D   8   8   LDA $00AF
00:8230   8   8   BIT #$80
00:8232   8   8   BEQ $00:8239      ; A clear bit seven leaves it clear.
00:8234   8   8   LDA #$01
00:8236   8   8   TSB $1FB2         ; Otherwise set gate bit zero.
00:8239   8   8   LDA $7EFFFF       ; Check the long WRAM initialization byte.
00:823D   8   8   BNE $00:8264      ; A nonzero value bypasses the three initialization transfers.
00:823F   8   8   JSR $83D5         ; A zero ID skips the initial queue clear and command test.
00:8242   8   8   LDA #$00
00:8244   8   8   STA $7EFFC7       ; Clear the companion initialization byte.
00:8248   8   8   LDA #$01
00:824A   8   8   STA $7EFFFF       ; Mark the initialization complete.
00:824E   8   8   LDY #$F9
00:8250   8   8   JSR $83D5         ; Transfer ID one with command $F9.
00:8253   8   8   LDA #$02
00:8255   8   8   LDY #$F9
00:8257   8   8   JSR $83D5         ; Transfer ID two with the same command.
00:825A   8   8   LDA #$FF
00:825C   8   8   STA $7EFFFC       ; Seed the preceding byte with $FF.
00:8260   8   8   STA $7EFFFD       ; Seed the primary cache with $FF.
00:8264   8   8   JSR $8641         ; Continue regardless of whether initialization ran.
00:8267   8   8   JSR $8567         ; Queue the following command.
```

### 00:830C

Additional request $11

```asm
; Source    M   X   Instruction       Interpretation
00:830C   8   8   LDA $7EFFCA       ; Load the saved command byte.
00:8310   8   8   JSR $8579         ; Queue with zero parameter.
00:8313   8   8   JSR $8162         ; Yield before examining the gate.
00:8316   8   8   LDA $1FB2
00:8319   8   8   BIT #$01
00:831B   8   8   BNE $00:8322      ; Bit zero can skip this call altogether.
00:831D   8   8   LDA #$11
00:831F   8   8   JSR $84CA         ; Request $11. Even here the inner gate separately tests bit one.
00:8322   8   8   LDY #$FF          ; Both paths overwrite Y.
00:8324   8   8   JSR $855B         ; Queue the next command with parameter $FF.
00:8327   8   8   LDA #$1E
00:8329   8   8   JSR $816E         ; Schedule a 30-count delay.
```

### 00:88C0

Clear the low gate bit on interruption

```asm
; Source    M   X   Instruction       Interpretation
00:88C0   8   8   LDX $39
00:88C2   8   8   BEQ $00:88E0      ; Return if the task byte is zero.
00:88C4   8   8   LDA $AD
00:88C6   8   8   BIT #$10
00:88C8   8   8   BEQ $00:88E0      ; Require input bit four.
00:88CA   8   8   LDA #$01
00:88CC   8   8   TRB $1FB2         ; Clear only bit zero of the global request gate.
00:88CF   8   8   LDA #$F1
00:88D1   8   8   JSR $8579         ; Queue the next command without passing through $84CA.
00:88D4   8   8   LDA #$02
00:88D6   8   8   STA $38           ; Set the new task state and discard the old progress bytes.
00:88D8   8   8   STZ $39
00:88DA   8   8   STZ $3A
00:88DC   8   8   STZ $3B
00:88DE   8   8   STZ $3C
00:88E0   8   8   RTS
```

### 00:897A

Additional request $1C

```asm
; Source    M   X   Instruction       Interpretation
00:897A  16   8   SEP #$20          ; Return to byte A after word stores.
00:897C   8   8   JSR $8B7C         ; Run setup.
00:897F   8   8   LDA #$01
00:8981   8   8   STA $09DE         ; Set the two state bytes.
00:8984   8   8   STA $09E6
00:8987   8   8   JSL $008879       ; Run the long setup helper.
00:898B   8   8   JSR $9043         ; Prepare the next phase.
00:898E   8   8   LDA #$1C
00:8990   8   8   JSR $84CA         ; Request $1C. Its primary record has three prerequisites.
00:8993   8   8   JSL $04DA74       ; Continue through the shared services without testing the returned flags.
00:8997   8   8   JSL $078321       ; Run the first bank-$07 step.
00:899B   8   8   JSL $078363       ; Run the second bank-$07 step.
00:899F   8   8   JSL $04DA6B       ; Resume bank-$04 processing.
00:89A3   8   8   JSL $04DA65       ; Finish this setup pass.
00:89A7   8   8   RTS
```

### 00:9146

Stage zero checkpoint five

```asm
; Source    M   X   Instruction       Interpretation
00:9146   8   8   JSR $A52B         ; Prepare the stage.
00:9149   8   8   STZ $1FAE         ; Select stage zero.
00:914C   8   8   STZ $1FD1
00:914F   8   8   LDA #$05
00:9151   8   8   STA $1FB5         ; Set checkpoint five.
00:9154   8   8   JSR $A54F         ; Finish loading and shift the camera before requesting the transition.
00:9157   8   8   LDA #$25          ; Request $25 maps through $06:809C to record $06:8131, with three prerequisites.
00:9159   8   8   JSR $84CA         ; Near call uses program bank $00, even though DB is $06.
00:915C   8   8   JSR $9571         ; Proceed directly to post-load setup without a return test.
00:915F   8   8   JSR $95BD         ; Run the remaining setup step.
00:9162   8   8   RTS
```

### 00:9B5C

Camera arrival test

```asm
; Source    M   X   Instruction       Interpretation
00:9B5C   8   8   REP #$21          ; Widen A and clear carry.
00:9B5E  16   8   LDA $1E60
00:9B61  16   8   ADC #$0020        ; Move by 32.
00:9B64  16   8   STA $1E60
00:9B67  16   8   CMP $D6
00:9B69  16   8   BEQ $00:9B6D      ; Equality still takes the ordinary transition path.
00:9B6B  16   8   BPL $00:9B72      ; Only an unequal result with N clear enters finalization.
00:9B6D  16   8   SEP #$20
00:9B6F   8   8   JMP $DE3A         ; Continue outside this controller.
```

### 00:9B72

Stage-indexed tail request

```asm
; Source    M   X   Instruction       Interpretation
00:9B72  16   8   LDA $D6           ; Restore the target word after overshoot.
00:9B74  16   8   STA $1E60
00:9B77  16   8   STA $1E7C
00:9B7A  16   8   SEP #$20          ; Select byte A before the long calls.
00:9B7C   8   8   JSL $04DBA6       ; Rebuild player capacity.
00:9B80   8   8   PHD
00:9B81   8   8   PEA $09D8
00:9B84   8   8   PLD               ; Temporarily select player D=$09D8.
00:9B85   8   8   JSL $00E5CC       ; Apply the checkpoint to the player.
00:9B89   8   8   PLD               ; Restore the task direct page before the service uses scratch.
00:9B8A   8   8   LDA #$01
00:9B8C   8   8   STA $1F45         ; Set both setup flags.
00:9B8F   8   8   STA $1F4F
00:9B92   8   8   LDA #$02
00:9B94   8   8   STA $D2           ; Commit phase two and clear its subphase.
00:9B96   8   8   STZ $D3
00:9B98   8   8   LDX $1FAE         ; X is the current stage byte.
00:9B9B   8   8   LDA $890B,X       ; Load from $06:890B plus X. Stage five yields request $2B.
00:9B9E   8   8   JMP $84CA         ; JMP pushes no new return address. The near service returns to this routine's caller. All phase writes precede the request gate.
```

### 00:9DD8

Check progress before milestones

```asm
; Source    M   X   Instruction       Interpretation
00:9DD8   8   8   LDA $1FAF
00:9DDB   8   8   CMP #$05
00:9DDD   8   8   BNE $00:9DE2      ; Only values other than five reach the ownership tests.
00:9DDF   8   8   JMP $9E36         ; Progress five takes the independent route.
```

### 00:9DE2

Two-weapon admission

```asm
; Source    M   X   Instruction       Interpretation
00:9DE2   8   8   JSR $A49D         ; Build ownership mask and count.
00:9DE5   8   8   TAY
00:9DE6   8   8   LDA $01           ; Read count, separate from the mask copied to Y.
00:9DE8   8   8   CMP #$02
00:9DEA   8   8   BNE $00:9DF3      ; Exactly two weapons are required.
00:9DEC   8   8   BIT $1FB0
00:9DEF   8   8   BVS $00:9DF3      ; BIT on memory copies bit six of $1FB0 to V. A set bit skips the sequence.
00:9DF1   8   8   BRA $00:9E0A      ; Enter the $1B request path.
```

### 00:9DF3

All-eight admission

```asm
; Source    M   X   Instruction       Interpretation
00:9DF3   8   8   JSR $A49D         ; Recompute ownership. Z indicates a complete mask.
00:9DF6   8   8   BNE $00:9E02      ; Any missing bit skips the special sequence.
00:9DF8   8   8   LDA $1FAF
00:9DFB   8   8   BNE $00:9E02      ; Require zero progress.
00:9DFD   8   8   LDA $1FB0
00:9E00   8   8   BPL $00:9E24      ; Require bit seven of $1FB0 clear.
00:9E02   8   8   JSR $EEEE         ; Default setup runs without either request.
00:9E05   8   8   STZ $D1
00:9E07   8   8   STZ $D2
00:9E09   8   8   RTS
```

### 00:9E0A

Schedule the two-weapon transition

```asm
; Source    M   X   Instruction       Interpretation
00:9E0A   8   8   LDA #$1B          ; $1B indexes $06:8092. Offset $6B selects $06:80F2 with five prerequisites.
00:9E0C   8   8   JSR $84CA         ; Call before the temporary stage setup.
00:9E0F   8   8   JSR $A58E         ; Continue to stage $0C checkpoint seven independent of the service result.
00:9E12   8   8   LDY #$1C
00:9E14   8   8   JSR $B47A         ; Request the extra group.
00:9E17   8   8   JSR $8162         ; Synchronize.
00:9E1A   8   8   LDA #$40
00:9E1C   8   8   TSB $1FB0         ; Mark milestone bit six in $1FB0.
00:9E1F   8   8   LDA #$0C
00:9E21   8   8   STA $D3           ; Select subphase $0C.
00:9E23   8   8   RTS
```

### 00:9E24

Schedule the all-eight transition

```asm
; Source    M   X   Instruction       Interpretation
00:9E24   8   8   LDA #$21          ; $21 indexes $06:8098. Offset $91 selects $06:8118 with four prerequisites.
00:9E26   8   8   JSR $84CA         ; Call with byte A and byte indices.
00:9E29   8   8   JSR $A578         ; Continue to stage zero checkpoint three with no branch on carry or A.
00:9E2C   8   8   LDA #$E0
00:9E2E   8   8   TSB $1FB0         ; Set $E0 in the milestone byte, distinct from the gate at $1FB2.
00:9E31   8   8   LDA #$18
00:9E33   8   8   STA $D3           ; Select subphase $18.
00:9E35   8   8   RTS
```

### 00:9EF9

Additional request $31

```asm
; Source    M   X   Instruction       Interpretation
00:9EF9   8   8   LDA #$12
00:9EFB   8   8   STA $D3           ; Set subphase $12 before the request.
00:9EFD   8   8   LDA #$31
00:9EFF   8   8   JSR $84CA         ; Four prerequisites precede the primary transfer.
00:9F02   8   8   LDA #$03
00:9F04   8   8   STA $1FAE         ; Select stage three and checkpoint four independently of the result.
00:9F07   8   8   LDA #$04
00:9F09   8   8   STA $1FB5
00:9F0C   8   8   JSR $A52B         ; Prepare stage resources.
00:9F0F   8   8   LDY #$0A
00:9F11   8   8   JSR $B47A         ; Request group ten.
00:9F14   8   8   JSR $8162         ; Synchronize.
00:9F17   8   8   JMP $A54F         ; Continue with common checkpoint loading.
```

### 00:9FE8

Alternate stage-indexed tail request

```asm
; Source    M   X   Instruction       Interpretation
00:9FE8   8   8   REP #$20
00:9FEA  16   8   LDA $1E60
00:9FED  16   8   STA $D6           ; Save camera Y before shifting it up one page.
00:9FEF  16   8   SEC
00:9FF0  16   8   SBC #$0100
00:9FF3  16   8   STA $1E60
00:9FF6  16   8   SEC
00:9FF7  16   8   SBC #$0020
00:9FFA  16   8   STA $1E7C
00:9FFD  16   8   SEP #$20          ; Restore byte A.
00:9FFF   8   8   LDA $1FDB
00:A002   8   8   CMP #$09
00:A004   8   8   BNE $00:A012      ; Only marker nine at $1FDB takes this path.
00:A006   8   8   STZ $1FDB         ; Clear the marker before requesting anything.
00:A009   8   8   LDX $1FAE         ; Read the current stage into X.
00:A00C   8   8   LDA $890B,X       ; Read the same stage request table.
00:A00F   8   8   JMP $84CA         ; Enter the same near service by tail jump.
```

### 00:A012

Skip alternate request

```asm
; Source    M   X   Instruction       Interpretation
00:A012   8   8   RTS               ; Return without touching the request cache.
```

### 00:A0A5

Timed transition dispatch

```asm
; Source    M   X   Instruction       Interpretation
00:A0A5   8   8   LDX $D3
00:A0A7   8   8   JMP ($A0AA,X)     ; Five word entries are indexed by the unscaled subphase in X.
```

### 00:A0B4

Save the live stage and seed the delay

```asm
; Source    M   X   Instruction       Interpretation
00:A0B4   8   8   LDA #$02
00:A0B6   8   8   STA $D3           ; Enter subphase two.
00:A0B8   8   8   LDA $1FAE
00:A0BB   8   8   STA $00E0         ; Save the current stage and checkpoint in $E0 and $E1.
00:A0BE   8   8   LDA $1FB5
00:A0C1   8   8   STA $00E1
00:A0C4   8   8   LDY #$02
00:A0C6   8   8   JSR $8561         ; Queue the preceding command with parameter two.
00:A0C9   8   8   LDA #$3C
00:A0CB   8   8   STA $D6           ; Seed 60 before the timed request.
00:A0CD   8   8   RTS
```

### 00:A0CE

Issue the timed request once

```asm
; Source    M   X   Instruction       Interpretation
00:A0CE   8   8   DEC $D6           ; Decrement before testing.
00:A0D0   8   8   BNE $00:A0E5      ; Nonzero returns before the call.
00:A0D2   8   8   LDA #$04
00:A0D4   8   8   STA $D3           ; Commit subphase four.
00:A0D6   8   8   LDA #$3C
00:A0D8   8   8   STA $D6           ; Reload 60 here. Common setup later replaces it with a word camera target.
00:A0DA   8   8   STZ $09D1
00:A0DD   8   8   LDA #$2C          ; $2C indexes $06:80A3. Offset $D1 selects $06:8158 with four prerequisites.
00:A0DF   8   8   JSR $84CA         ; Issue the request after the state changes.
00:A0E2   8   8   JSR $A578         ; Load stage zero checkpoint three even if the request was gated off.
00:A0E5   8   8   RTS
```

### 00:A49D

Compute the ownership mask and count

```asm
; Source    M   X   Instruction       Interpretation
00:A49D   8   8   STZ $00           ; Clear the two caller scratch bytes.
00:A49F   8   8   STZ $01
00:A4A1   8   8   LDX #$0E          ; Start at byte offset fourteen.
00:A4A3   8   8   ASL $00
00:A4A5   8   8   BIT $1FBC,X       ; Test bit six in every second byte from $1FCA down to $1FBC.
00:A4A8   8   8   BVC $00:A4B0      ; Skip missing weapons.
00:A4AA   8   8   LDA #$01
00:A4AC   8   8   TSB $00
00:A4AE   8   8   INC $01           ; Increment the count only for a set bit.
00:A4B0   8   8   DEX
00:A4B1   8   8   DEX
00:A4B2   8   8   BPL $00:A4A3      ; Repeat eight times.
00:A4B4   8   8   LDA $00
00:A4B6   8   8   CMP #$FF          ; Return Z set when the completed mask equals $FF.
00:A4B8   8   8   RTS
```

### 00:A54F

Load and offset the selected checkpoint

```asm
; Source    M   X   Instruction       Interpretation
00:A54F   8   8   JSR $DD5E         ; Reset the loading state.
00:A552   8   8   JSR $A1C9         ; Load the selected checkpoint.
00:A555   8   8   LDA #$04
00:A557   8   8   STA $1F23
00:A55A   8   8   STA $1F22
00:A55D   8   8   JSR $8162         ; Synchronize before the adjustment.
00:A560   8   8   REP #$20
00:A562  16   8   LDA $1E60
00:A565  16   8   STA $D6           ; Replace $D6 and $D7 with target Y.
00:A567  16   8   SEC
00:A568  16   8   SBC #$0100        ; Shift the working Y up 256.
00:A56B  16   8   STA $1E60
00:A56E  16   8   SEC
00:A56F  16   8   SBC #$0020        ; Subtract another 32 for the companion value.
00:A572  16   8   STA $1E7C
00:A575  16   8   SEP #$20          ; Restore byte A.
00:A577   8   8   RTS
```

### 00:A578

Select stage zero checkpoint three

```asm
; Source    M   X   Instruction       Interpretation
00:A578   8   8   STZ $1FAE         ; Clear the current stage.
00:A57B   8   8   LDA #$03
00:A57D   8   8   STA $1FB5         ; Write checkpoint three.
00:A580   8   8   JSR $A52B         ; Prepare the stage.
00:A583   8   8   LDY #$0A
00:A585   8   8   JSR $B47A         ; Request group ten.
00:A588   8   8   JSR $8162         ; Synchronize.
00:A58B   8   8   JMP $A54F         ; Tail into common loading.
```

### 00:A58E

Select stage twelve checkpoint seven

```asm
; Source    M   X   Instruction       Interpretation
00:A58E   8   8   LDA #$0C
00:A590   8   8   STA $1FAE         ; Set stage $0C.
00:A593   8   8   LDA #$07
00:A595   8   8   STA $1FB5         ; Set checkpoint seven.
00:A598   8   8   JSR $A52B         ; Prepare the stage.
00:A59B   8   8   LDY #$0A
00:A59D   8   8   JSR $B47A         ; Request group ten.
00:A5A0   8   8   JSR $8162         ; Synchronize.
00:A5A3   8   8   JMP $A54F         ; Tail into common loading.
```

### 00:C2C7

Use the long wrapper from a different direct page

```asm
; Source    M   X   Instruction       Interpretation
00:C2C7   8   8   LDA $1FD6
00:C2CA   8   8   STA $29
00:C2CC   8   8   JSL $038063       ; Count acquired weapons in the current context.
00:C2D0   8   8   BEQ $00:C2DA      ; A full count selects the other request.
00:C2D2   8   8   LDA #$1D
00:C2D4   8   8   JSL $0084BC       ; Request $1D through $00:84BC. That wrapper sets D to zero only for its near call.
00:C2D8   8   8   BRA $00:C2E4      ; Both branches converge after D and P are restored.
```

### 00:C2DA

Full-count wrapper path

```asm
; Source    M   X   Instruction       Interpretation
00:C2DA   8   8   LDA #$3F
00:C2DC   8   8   STA $29           ; Override the current cursor.
00:C2DE   8   8   LDA #$23
00:C2E0   8   8   JSL $0084BC       ; Request $23 through the same wrapper.
00:C2E4   8   8   LDA #$FF
00:C2E6   8   8   STA $2A           ; Seed previous cursor $FF in caller space.
00:C2E8   8   8   STZ $2E
00:C2EA   8   8   STZ $2B
00:C2EC   8   8   STZ $1F57
00:C2EF   8   8   STZ $1F58
00:C2F2   8   8   LDA #$02
00:C2F4   8   8   STA $01           ; Enter mode two in that same direct page.
00:C2F6   8   8   STZ $02
00:C2F8   8   8   STZ $03
00:C2FA   8   8   RTS
```

### 03:8063

Count ownership for the wrapper caller

```asm
; Source    M   X   Instruction       Interpretation
03:8063   8   8   SEP #$30          ; Normalize A and index widths.
03:8065   8   8   LDA #$00
03:8067   8   8   LDX #$0E
03:8069   8   8   BIT $1FBC,X       ; Read bit six of the same eight ownership records.
03:806C   8   8   BVC $03:806F      ; Increment only when set.
03:806E   8   8   INC A
03:806F   8   8   DEX
03:8070   8   8   DEX
03:8071   8   8   BPL $03:8069      ; Visit offsets fourteen through zero.
03:8073   8   8   STA $2C           ; Save the count at caller D plus $2C.
03:8075   8   8   CMP #$08          ; Return Z set for eight.
03:8077   8   8   RTL
```

### 04:D8E1

Long call from another program bank

```asm
; Source    M   X   Instruction       Interpretation
04:D8E1   8   8   LDA $8917         ; With DB=$06, $8917 is stage table element twelve, selecting $29.
04:D8E4   8   8   JSL $0084BC       ; Pass $29 through the wrapper without switching program banks manually.
04:D8E8   8   8   LDA #$01
04:D8EA   8   8   STA $1FB5         ; Set checkpoint one.
04:D8ED   8   8   LDA #$80
04:D8EF   8   8   STA $1F36         ; Set the transition flag without inspecting the returned accumulator.
04:D8F2   8   8   RTL
```

### 05:AA23

Wait for the preceding task

```asm
; Source    M   X   Instruction       Interpretation
05:AA23   8   8   LDA $0040
05:AA26   8   8   BEQ $05:AA29      ; A zero task byte enables the transition.
05:AA28   8   8   RTL
```

### 05:AA29

Long-call counterpart of the timed request

```asm
; Source    M   X   Instruction       Interpretation
05:AA29   8   8   LDA #$2C
05:AA2B   8   8   JSL $0084BC       ; Use the same request $2C as $00:A0DF but through the wrapper.
05:AA2F   8   8   JSL $04D1EF       ; Unlock the player independently of the request outcome.
05:AA33   8   8   JML $02D928       ; Release the caller's record.
```

### 00:80F5

Unrecognized command fallback

```asm
; Source    M   X   Instruction       Interpretation
00:80F5   8  16   LDA $007F5E       ; This path loops without returning a status. The $F9 and $FA cases above both bypass it.
00:80F9   8  16   BRA $00:80F5
```

### 00:851B

Adjacent parameterized wrapper

```asm
; Source    M   X   Instruction       Interpretation
00:851B   8   8   PHP               ; This separate entry is shown for comparison with a byte-index caller. Its external use is unconfirmed.
00:851C   8   8   REP #$20          ; Widen A while retaining the incoming index width.
00:851E  16   8   PHD
00:851F  16   8   PEA $0000
00:8522  16   8   PLD               ; Install D zero.
00:8523  16   8   STY $04           ; Save Y starting at direct-page offset four. Only its low byte is consumed after normalization.
00:8525  16   8   JSR $852B         ; The internal call enters $852B with M16.
```

### 00:8528

Restore the adjacent context

```asm
; Source    M   X   Instruction       Interpretation
00:8528   8   8   PLD               ; Restore the saved direct page.
00:8529   8   8   PLP               ; Restore entry flags and widths.
```

### 00:852A

Return from the adjacent wrapper

```asm
; Source    M   X   Instruction       Interpretation
00:852A   8   8   RTL               ; Long return.
```

### 00:8D14

Independent gate setter

```asm
; Source    M   X   Instruction       Interpretation
00:8D14  16   8   SEP #$20          ; Reestablish byte A after word coordinate stores.
00:8D16   8   8   LDA #$01
00:8D18   8   8   TSB $1FB2         ; Set bit zero while preserving the other flags.
00:8D1B   8   8   JMP $8669         ; Continue through the task helper.
```

### 00:8DFA

Clear the task gate

```asm
; Source    M   X   Instruction       Interpretation
00:8DFA   8   8   LDA #$01
00:8DFC   8   8   TRB $1FB2         ; Clear bit zero, leaving bit one unchanged.
00:8DFF   8   8   STZ $39           ; Clear the four task bytes.
00:8E01   8   8   STZ $3A
00:8E03   8   8   STZ $3B
00:8E05   8   8   STZ $3C
00:8E07   8   8   LDX #$30
00:8E09   8   8   JSR $81B9         ; Process task offset $30.
00:8E0C   8   8   LDX #$40
00:8E0E   8   8   JSR $81B9         ; Process task offset $40.
00:8E11   8   8   JMP $8641         ; Continue with transition setup.
```

### 03:B34D

Upper bits alone do not block a request

```asm
; Source    M   X   Instruction       Interpretation
03:B34D   8   8   LDA #$C0
03:B34F   8   8   TSB $1FB2         ; Set bits seven and six while preserving the two tested low bits.
03:B352   8   8   STZ $1F27
03:B355   8   8   STZ $00
03:B357   8   8   DEC $0A54
03:B35A   8   8   LDX $1FAE         ; Load the stage byte.
03:B35D   8   8   LDA $890B,X       ; Read the matching stage request from DB=$06.
03:B360   8   8   JSL $0084BC       ; Reach the wrapper with the upper flags already set.
03:B364   8   8   LDA #$01
03:B366   8   8   TRB $1F5F         ; Continue clearing encounter state.
03:B369   8   8   STZ $1F4F
03:B36C   8   8   STZ $1F45
03:B36F   8   8   JML $04D1EF       ; Tail transfer to player unlock.
```

### 00:A0E6

Camera phase after request $2C

```asm
; Source    M   X   Instruction       Interpretation
00:A0E6   8   8   REP #$21          ; Resume with word A and clear carry.
00:A0E8  16   8   LDA $1E60
00:A0EB  16   8   ADC #$0020
00:A0EE  16   8   STA $1E60
00:A0F1  16   8   CMP $D6           ; Compare with the camera target written by $A565.
00:A0F3  16   8   BEQ $00:A0F7      ; Equality still uses the ordinary step.
00:A0F5  16   8   BPL $00:A0FC      ; N clear after unequal comparison selects final positioning.
00:A0F7  16   8   SEP #$20
00:A0F9   8   8   JMP $DE3A         ; Continue the ordinary transition.
```

### 00:A0FC

Final positioning after request $2C

```asm
; Source    M   X   Instruction       Interpretation
00:A0FC  16   8   LDA $D6
00:A0FE  16   8   STA $1E60         ; Clamp both coordinate words to the stored target.
00:A101  16   8   STA $1E7C
00:A104  16   8   SEP #$20          ; Reestablish byte A.
00:A106   8   8   PHD
00:A107   8   8   PEA $09D8
00:A10A   8   8   PLD
00:A10B   8   8   JSL $00E5CC       ; Apply the checkpoint using player D.
00:A10F   8   8   PLD               ; Restore task D.
00:A110   8   8   REP #$20
00:A112  16   8   STZ $1E80
00:A115  16   8   LDA #$00E0
00:A118  16   8   STA $1E82
00:A11B  16   8   STZ $1E84
00:A11E  16   8   STA $1E86
00:A121  16   8   SEP #$20
00:A123   8   8   INC $D3           ; Increment twice to reach offset six.
00:A125   8   8   INC $D3
00:A127   8   8   JMP $8669         ; Continue through the task service.
```

### 00:A12A

Wait for the transition nibble

```asm
; Source    M   X   Instruction       Interpretation
00:A12A   8   8   LDA $B4
00:A12C   8   8   AND #$0F
00:A12E   8   8   CMP #$0F
00:A130   8   8   BNE $00:A136      ; Advance only on low nibble fifteen.
00:A132   8   8   INC $D3           ; Increment twice to reach offset eight.
00:A134   8   8   INC $D3
00:A136   8   8   LDA #$01
00:A138   8   8   STA $1F45         ; Both paths restore the setup flags.
00:A13B   8   8   STA $1F4F
00:A13E   8   8   JSR $D957         ; Run the first transition helper.
00:A141   8   8   JMP $DD59         ; Continue through the second helper.
```

## Sources

- `docs/parity/native-code/x3/x3-additional-checkpoints-00.md`
- `docs/parity/native-code/x3/x3-additional-checkpoints-12.md`
- `docs/parity/native-code/x3/x3-stage-route.md`
- `docs/parity/native-code/x3/x3-life-cycle.md`
- `docs/parity/native-code/x3/x3-service-01802b.md`
- `docs/parity/native-code/x3/x3-doppler-route.md`
- `docs/parity/native-code/x3/x3-service-04d8cf.md`
- `XSharp/Engine/Demos/X3StageOpening.cs`
- `XSharp.Tests/X3StageOpeningTests.cs`

## Open questions

- The stage-five request $2B resolves through $06:80A2 to offset $CB, record $06:8152. Its four prerequisite identifiers and order agree with the comment in X3StageOpening.cs. That model budgets 37 accepted inputs for this portion of the Catfish opening. Its ReadRemaining gate and decoder-state test omit $1FB2. The ROM can skip the service when either low bit is set, so that fixed cost needs a separate check if such a snapshot is reachable.
- The static transfer paths assume normal binary arithmetic. Port polls have no local timeout. No device communication, timing, media content or live stage behavior was examined. The inferred cost of individual transfers cannot be established from the handshake loop alone.
- The zero-header path and the separate parameterized $851B wrapper are decoded controls. The sampled callers do not establish live use of either path. Reads at $8077 and $8087 are bank-relative. No alternative DB mapping or caller-specific direct page beyond the shown cases is assumed. The selector and resolved primary are distinct fields. As a table-only example $28 reads offset $BA, whose header at $06:8141 is $30. No invocation of $28 is asserted.

# X3 — Shared CPU command gate, implicit X fallback and deferred queue

X3 USA revision 00, SHA-1 b226f7ec59283b05c1e276e2f433893f45027cac. All ten supplied calls are among 51 JSL and three JML sites with the full bank-zero target. The wrapper saves P and D, selects page zero and passes low A to an inner routine. Suppression, a synchronous control path and a two-byte queued command have different register effects. A zero lookup header uses the incoming low X byte. It is the stage in the indexed release paths and $FE after both Stage Select inventory outcomes. The wrapper restores the original carry and zero flags, so they cannot indicate success. XSharp can keep caller state transitions independent from command processing. For example, the two timed actors still commit their state and distinct timer values when the shared request is inhibited.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Absolute low WRAM | $1FB2 | 1 | Either low bit suppresses all work in $84CA. A separate tail caller uses bit 6 to choose its input. Bit 6 alone does not suppress the service. | `00:822A`, `00:8236`, `00:84CD`, `03:B57F` |
| Long WRAM | $7E:FFFD | 1 | Last selected header or fallback. Initialized to $FF on one path, shared with the parameterized sibling. Only the zero-header path compares it. | `00:8260`, `00:84E8`, `00:84F2`, `00:853C` |
| Long WRAM | $7E:FFFE | 1 | Expected control acknowledgement. Consuming a queued command increments it modulo 256. The synchronous terminal path resets it to one. | `00:840C`, `00:84B7`, `08:8416`, `08:841D` |
| Service D = $0000 | +$00 | 2 | Zero-extended selector used for a threefold index. This is scratch, not the original actor status. | `00:84C3`, `00:83DC`, `00:83DF` |
| Service D = $0000 | +$02 | 1 | Mode byte supplied in Y and tested during command setup. | `00:83D5`, `00:8415` |
| Absolute low WRAM | $09A2 | 32 | Sixteen two-byte command records at even offsets. First byte is command and second is parameter. No occupancy count is stored in the records. | `00:8400`, `00:8580`, `00:8584`, `01:8037`, `08:8421`, `08:8427` |
| Absolute low WRAM | $09D3 | 1 | Next write offset, even and masked to $1E. This producer does not distinguish wrapping onto the reader from an empty queue. | `00:8406`, `00:857D`, `00:858C`, `08:840E` |
| Absolute low WRAM | $09D4 | 1 | Next read offset in bytes. Advance by two only after accepting a command. | `00:8409`, `08:840B`, `08:844A` |
| Absolute low WRAM | $09CE | 1 | First NMI consumer gate, tested after the display service. | `08:8027` |
| Absolute low WRAM | $09D0 | 1 | Second NMI gate. Both bytes must be zero. | `08:802A`, `08:802D` |
| Data bank $06 | $890B | 1 | Base of a byte lookup indexed by stage in four callers. Another caller reads its fixed offset $0C. The stage-indexed path also supplies X unchanged to the fallback. | `3D:FBC4`, `03:B35D`, `07:93DF`, `3C:C959`, `04:D8E1` |
| Absolute low WRAM | $1F39 | 1 | Independent caller gate for the paired optional $27 and $1A requests. It does not replace the low-bit check inside the service. | `13:E506`, `13:E634`, `04:9DF4`, `02:E804` |
| Absolute low WRAM | $1F18 | 1 | Transition selection written after a separate stage test regardless of command inhibition. The $07:BC93 branch uses the opposite equality sense from $13:E516. | `13:E51A`, `07:BC97` |
| Selector D = $1E58 | +$29 | 1 | Cursor byte offset copied from saved selection, overridden to $3F for a full inventory. | `00:C2CA`, `00:C2DC` |
| Selector D = $1E58 | +$2C | 1 | Number of set ownership bits from the later counter call. Earlier page-zero use writes to $002C. | `03:8073`, `00:C2CC` |
| Actor D | +$39 | 1 | Post-decrement progress timer. The first caller sets ten at completion, the second retains two. | `05:8F53`, `05:8F7E`, `07:90E5`, `07:90EB` |
| Actor D | +$27 | 1 | Progress in low seven bits, bit 7 set when advancing. Only low value $20 takes either completion path. | `05:8F5B`, `05:8F66`, `07:90ED`, `07:90F8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:84C5` | `CA 84` | `00` | `00:84CA` | `00:84C4` | Near call in the explicitly selected program bank $00. |
| `00:84DB` | `77 80` | `06` | `06:8077` | `00:84DA` | First byte lookup under DBR $06. No upper bound is tested. |
| `00:84DF` | `87 80` | `06` | `06:8087` | `00:84DE` | Second byte lookup at the supplied byte offset. |
| `00:84FE` | `88 80` | `06` | `06:8088` | `00:84FD` | Cursor origin for the following control bytes. |
| `00:84E5` | `FD 84` | `00` | `00:84FD` | `00:84E4` | Nonzero-header prefix scan. |
| `00:8508` | `D5 83` | `00` | `00:83D5` | `00:8507` | Nested mode $F9 call with cursor saved. |
| `00:84EF` | `D5 83` | `00` | `00:83D5` | `00:84EE` | Mode $FA tail using the outstanding near frame. |
| `00:84FB` | `79 85` | `00` | `00:8579` | `00:84FA` | Equal fallback queues $FB with no parameter. |
| `00:8517` | `D5 83` | `00` | `00:83D5` | `00:8516` | Independent direct mode $F9 request. |
| `00:8526` | `2B 85` | `00` | `00:852B` | `00:8525` | Parameterized sibling entry. |
| `00:8539` | `FD 84` | `00` | `00:84FD` | `00:8538` | Sibling shares the prefix service. |
| `00:8545` | `7D 85` | `00` | `00:857D` | `00:8544` | Queue with Y supplied by the sibling. |
| `00:8553` | `7D 85` | `00` | `00:857D` | `00:8552` | Queue sibling cache hit with its saved Y. |
| `08:8025` | `E0 22` | `7E` | `7E:22E0` | `08:8024` | Relocated display service executes at $7E:22E0 from ROM source $08:82E0. |
| `08:8030` | `09 24` | `7E` | `7E:2409` | `08:802F` | Relocated short JSR stored at $08:802F, executed at $7E:202F. |
| `3D:FBAA` | `C1 FB` | `3D` | `3D:FBC1` | `3D:FBA3` | Hotareeca substate four selects the indexed command route. |
| `3D:FBC5` | `0B 89` | `06` | `06:890B` | `3D:FBC4` | Stage-indexed request table in the default data bank. |
| `04:D8E2` | `17 89` | `06` | `06:8917` | `04:D8E1` | Fixed data-bank address equal to $890B + $0C. |
| `05:A8B6` | `23 AA` | `05` | `05:AA23` | `05:A8A2` | First pilot word table, offset $0C. |
| `05:A8C4` | `23 AA` | `05` | `05:AA23` | `05:A8A7` | Alternate pilot word table, offset $0C. |
| `05:AA30` | `EF D1 04` | encoded | `04:D1EF` | `05:AA2F` | Independent player-state service after the command. |
| `05:AA34` | `28 D9 02` | encoded | `02:D928` | `05:AA33` | Long removal tail after the command. |
| `00:C228` | `36 C2` | `00` | `00:C236` | `00:C20A` | Stage Select phase zero uses the relative program bank of this table. |
| `00:C23F` | `63 80 03` | encoded | `03:8063` | `00:C23E` | First count uses absolute page zero. |
| `00:C2CD` | `63 80 03` | encoded | `03:8063` | `00:C2CC` | Repeated count writes to the selector page. |
| `13:E503` | `0F 85 00` | encoded | `00:850F` | `13:E502` | Separate direct service before checking the gate. |
| `13:E513` | `CF D8 04` | encoded | `04:D8CF` | `13:E512` | Test stage independently after either request branch. |
| `13:E51E` | `DC B1 00` | encoded | `00:B1DC` | `13:E51D` | Outer transition for the stage $0C route. |
| `13:E631` | `EF D1 04` | encoded | `04:D1EF` | `13:E630` | Player helper before the second gate. |
| `05:8F6B` | `2B 80 01` | encoded | `01:802B` | `05:8F6A` | First progress cue. |
| `07:90FD` | `2B 80 01` | encoded | `01:802B` | `07:90FC` | Second progress cue. |
| `05:8F81` | `FC 92` | `05` | `05:92FC` | `05:8F80` | First local setup. |
| `05:8F84` | `EF D1 04` | encoded | `04:D1EF` | `05:8F83` | First player helper. |
| `07:910C` | `EF D1 04` | encoded | `04:D1EF` | `07:910B` | Second player helper. |
| `3D:FBEE` | `28 D9 02` | encoded | `02:D928` | `3D:FBED` | Hotareeca release tail. |
| `3D:FBC8` | `BC 84 00` | encoded | `00:84BC` | `3D:FBC7` | Stage-indexed command before mode reset. Full bank-zero operand. |
| `04:D8E5` | `BC 84 00` | encoded | `00:84BC` | `04:D8E4` | Fixed stage-table request before checkpoint write. Full bank-zero operand. |
| `04:9E14` | `BC 84 00` | encoded | `00:84BC` | `04:9E13` | Gated victory request. Full bank-zero operand. |
| `05:AA2C` | `BC 84 00` | encoded | `00:84BC` | `05:AA2B` | Pilot release request. Full bank-zero operand. |
| `00:C2D5` | `BC 84 00` | encoded | `00:84BC` | `00:C2D4` | Partial inventory. Full bank-zero operand. |
| `00:C2E1` | `BC 84 00` | encoded | `00:84BC` | `00:C2E0` | Complete inventory. Full bank-zero operand. |
| `13:E50F` | `BC 84 00` | encoded | `00:84BC` | `13:E50E` | Stage transition gate. Full bank-zero operand. |
| `13:E63D` | `BC 84 00` | encoded | `00:84BC` | `13:E63C` | Timed setup gate. Full bank-zero operand. |
| `05:8F8A` | `BC 84 00` | encoded | `00:84BC` | `05:8F89` | Ten-tick completion. Full bank-zero operand. |
| `07:9112` | `BC 84 00` | encoded | `00:84BC` | `07:9111` | Two-tick completion. Full bank-zero operand. |
| `03:C8CE` | `0F 85 00` | encoded | `00:850F` | `03:C8CD` | First operation on this route, separate from the gated request. |
| `03:C8DA` | `BC 84 00` | encoded | `00:84BC` | `03:C8D9` | Optional $27 before the route that can set $1F18 to $05. |
| `03:C8E1` | `CF D8 04` | encoded | `04:D8CF` | `03:C8E0` | Recompute the stage test after the request gate. |
| `03:C8EC` | `DC B1 00` | encoded | `00:B1DC` | `03:C8EB` | Long route handoff after writing the new byte. |
| `03:D0B4` | `0F 85 00` | encoded | `00:850F` | `03:D0B3` | First operation on this route, separate from the gated request. |
| `03:D0C0` | `BC 84 00` | encoded | `00:84BC` | `03:D0BF` | Optional $27 before the route that can set $1F18 to $09. |
| `03:D0D0` | `DC B1 00` | encoded | `00:B1DC` | `03:D0CF` | Long route handoff after writing the new byte. |
| `07:BC80` | `0F 85 00` | encoded | `00:850F` | `07:BC7F` | First operation on this route, separate from the gated request. |
| `07:BC8C` | `BC 84 00` | encoded | `00:84BC` | `07:BC8B` | Optional $27 before the route that can set $1F18 to $05. |
| `07:BC90` | `CF D8 04` | encoded | `04:D8CF` | `07:BC8F` | Recompute the stage test after the request gate. |
| `07:BC9B` | `DC B1 00` | encoded | `00:B1DC` | `07:BC9A` | Long route handoff after writing the new byte. |
| `13:DD12` | `0F 85 00` | encoded | `00:850F` | `13:DD11` | First operation on this route, separate from the gated request. |
| `13:DD1E` | `BC 84 00` | encoded | `00:84BC` | `13:DD1D` | Optional $27 before the route that can set $1F18 to $0B. |
| `13:DD22` | `CF D8 04` | encoded | `04:D8CF` | `13:DD21` | Recompute the stage test after the request gate. |
| `13:DD2D` | `DC B1 00` | encoded | `00:B1DC` | `13:DD2C` | Long route handoff after writing the new byte. |
| `13:EACC` | `0F 85 00` | encoded | `00:850F` | `13:EACB` | First operation on this route, separate from the gated request. |
| `13:EAD8` | `BC 84 00` | encoded | `00:84BC` | `13:EAD7` | Optional $27 before the route that can set $1F18 to $08. |
| `13:EADC` | `CF D8 04` | encoded | `04:D8CF` | `13:EADB` | Recompute the stage test after the request gate. |
| `13:EAE7` | `DC B1 00` | encoded | `00:B1DC` | `13:EAE6` | Long route handoff after writing the new byte. |
| `13:F2B3` | `0F 85 00` | encoded | `00:850F` | `13:F2B2` | First operation on this route, separate from the gated request. |
| `13:F2BF` | `BC 84 00` | encoded | `00:84BC` | `13:F2BE` | Optional $27 before the route that can set $1F18 to $06. |
| `13:F2C6` | `CF D8 04` | encoded | `04:D8CF` | `13:F2C5` | Recompute the stage test after the request gate. |
| `13:F2D1` | `DC B1 00` | encoded | `00:B1DC` | `13:F2D0` | Long route handoff after writing the new byte. |
| `39:9CA8` | `0F 85 00` | encoded | `00:850F` | `39:9CA7` | First operation on this route, separate from the gated request. |
| `39:9CB4` | `BC 84 00` | encoded | `00:84BC` | `39:9CB3` | Optional $27 before the route that can set $1F18 to $04. |
| `39:9CB8` | `CF D8 04` | encoded | `04:D8CF` | `39:9CB7` | Recompute the stage test after the request gate. |
| `39:9CC3` | `DC B1 00` | encoded | `00:B1DC` | `39:9CC2` | Long route handoff after writing the new byte. |
| `3F:E655` | `0F 85 00` | encoded | `00:850F` | `3F:E654` | First operation on this route, separate from the gated request. |
| `3F:E661` | `BC 84 00` | encoded | `00:84BC` | `3F:E660` | Optional $27 before the route that can set $1F18 to $0A. |
| `3F:E671` | `DC B1 00` | encoded | `00:B1DC` | `3F:E670` | Long route handoff after writing the new byte. |
| `03:C9F3` | `BC 84 00` | encoded | `00:84BC` | `03:C9F2` | Gated $1A. No result test. |
| `03:D1DE` | `BC 84 00` | encoded | `00:84BC` | `03:D1DD` | Gated $1A. No result test. |
| `07:BDF4` | `BC 84 00` | encoded | `00:84BC` | `07:BDF3` | Gated $1A. No result test. |
| `13:DE3C` | `BC 84 00` | encoded | `00:84BC` | `13:DE3B` | Gated $1A. No result test. |
| `13:EBE8` | `BC 84 00` | encoded | `00:84BC` | `13:EBE7` | Gated $1A. No result test. |
| `13:F3E6` | `BC 84 00` | encoded | `00:84BC` | `13:F3E5` | Gated $1A. No result test. |
| `39:9DF2` | `BC 84 00` | encoded | `00:84BC` | `39:9DF1` | Gated $1A. No result test. |
| `3F:E78F` | `BC 84 00` | encoded | `00:84BC` | `3F:E78E` | Gated $1A. No result test. |
| `03:B35E` | `0B 89` | `06` | `06:890B` | `03:B35D` | Same indexed request table as Hotareeca. |
| `03:B361` | `BC 84 00` | encoded | `00:84BC` | `03:B360` | Incoming X is the stage byte. |
| `07:93E0` | `0B 89` | `06` | `06:890B` | `07:93DF` | Same indexed request table as Hotareeca. |
| `07:93E3` | `BC 84 00` | encoded | `00:84BC` | `07:93E2` | Incoming X is the stage byte. |
| `3C:C95A` | `0B 89` | `06` | `06:890B` | `3C:C959` | Same indexed request table as Hotareeca. |
| `3C:C95D` | `BC 84 00` | encoded | `00:84BC` | `3C:C95C` | Incoming X is the stage byte. |
| `00:A6CA` | `BC 84 00` | encoded | `00:84BC` | `00:A6C9` | Immediate request $28. The continuation switches D to $0D18 and increments the leading status. |
| `00:AC4B` | `BC 84 00` | encoded | `00:84BC` | `00:AC4A` | Immediate request $26. Write $78 to +$DE before a local jump. |
| `00:AE50` | `BC 84 00` | encoded | `00:84BC` | `00:AE4F` | Immediate request $2F. Set +$D3 to two and clear +$D4. |
| `00:BFA2` | `BC 84 00` | encoded | `00:84BC` | `00:BFA1` | Immediate request $20. Return to D = $0D18 and clear +$35. |
| `00:EDA4` | `BC 84 00` | encoded | `00:84BC` | `00:EDA3` | Immediate request $1E. Save D again and use page zero for the following $B47A call. |
| `00:EF44` | `BC 84 00` | encoded | `00:84BC` | `00:EF43` | Immediate request $1E. Save D again and use page zero for the following $B47A call. |
| `02:E80C` | `BC 84 00` | encoded | `00:84BC` | `02:E80B` | Immediate request $27. The short absolute $1F39 gate skips to state two. |
| `02:E995` | `BC 84 00` | encoded | `00:84BC` | `02:E994` | Immediate request $1A. Immediately replace A with selector zero and set substate six after initialization. |
| `05:9514` | `BC 84 00` | encoded | `00:84BC` | `05:9513` | Immediate request $2D. Follow $04:D169 and return directly. |
| `05:9B49` | `BC 84 00` | encoded | `00:84BC` | `05:9B48` | Immediate request $2E. Follow $04:D169 and return directly. |
| `05:9E33` | `BC 84 00` | encoded | `00:84BC` | `05:9E32` | Immediate request $1B. Seed local timer 30 and phase eight before RTL. |
| `05:AC62` | `BC 84 00` | encoded | `00:84BC` | `05:AC61` | Immediate request $22. Follow $04:D1EF and return directly. |
| `07:95B3` | `BC 84 00` | encoded | `00:84BC` | `07:95B2` | Immediate request $1A. Follow $04:D1EF and return directly. |
| `13:D75E` | `BC 84 00` | encoded | `00:84BC` | `13:D75D` | Immediate request $22. Follow $04:D1EF and return directly. |
| `3C:B7B1` | `BC 84 00` | encoded | `00:84BC` | `3C:B7B0` | Immediate request $1A. Follow $04:D1EF and return directly. |
| `3C:C632` | `BC 84 00` | encoded | `00:84BC` | `3C:C631` | Immediate request $1A. Follow $04:D1EF and return directly. |
| `05:B00B` | `BC 84 00` | encoded | `00:84BC` | `05:B00A` | Immediate request $22. After this call the actor changes its own local ID to $61 and clears a global bit. |
| `08:966E` | `BC 84 00` | encoded | `00:84BC` | `08:966D` | Immediate request $17. Long removal tail follows this call without checking A. |
| `13:C6DC` | `BC 84 00` | encoded | `00:84BC` | `13:C6DB` | Immediate request $1A. Clear a separate byte in bank $7F before returning. |
| `39:9509` | `BC 84 00` | encoded | `00:84BC` | `39:9508` | Immediate request $19. Between the $04:D5E5 and $04:D1EF services. The latter precedes clearing +$0B. |
| `3C:A636` | `BC 84 00` | encoded | `00:84BC` | `3C:A635` | Immediate request $1F. Between the $04:D5E5 and $04:D1EF services. The latter precedes clearing +$0B. |
| `3C:B628` | `BC 84 00` | encoded | `00:84BC` | `3C:B627` | Immediate request $27. This entry immediately widens both register sets and saves DBR on return. |
| `03:AEDE` | `BC 84 00` | encoded | `00:84BC` | `03:AEDD` | Long tail encodes the full bank-zero target and leaves the caller long return frame in place. |
| `03:B58D` | `BC 84 00` | encoded | `00:84BC` | `03:B58C` | Long tail encodes the full bank-zero target and leaves the caller long return frame in place. |
| `08:B973` | `BC 84 00` | encoded | `00:84BC` | `08:B972` | Long tail encodes the full bank-zero target and leaves the caller long return frame in place. |
| `00:8320` | `CA 84` | `00` | `00:84CA` | `00:831F` | Near call within bank zero as mapped here. |
| `00:8991` | `CA 84` | `00` | `00:84CA` | `00:8990` | Bank-local near call. The same bytes in an $80 mirror would stay in that mirror. |
| `00:915A` | `CA 84` | `00` | `00:84CA` | `00:9159` | Bank-local near call. The same bytes in an $80 mirror would stay in that mirror. |
| `00:9E0D` | `CA 84` | `00` | `00:84CA` | `00:9E0C` | Bank-local near call. The same bytes in an $80 mirror would stay in that mirror. |
| `00:9E27` | `CA 84` | `00` | `00:84CA` | `00:9E26` | Bank-local near call. The same bytes in an $80 mirror would stay in that mirror. |
| `00:9F00` | `CA 84` | `00` | `00:84CA` | `00:9EFF` | Bank-local near call. The same bytes in an $80 mirror would stay in that mirror. |
| `00:A0E0` | `CA 84` | `00` | `00:84CA` | `00:A0DF` | Bank-local near call. The same bytes in an $80 mirror would stay in that mirror. |
| `3D:FBD6` | `4A 80 01` | encoded | `01:804A` | `3D:FBD5` | Long call in Hotareeca release. |
| `3D:FBE6` | `E5 D5 04` | encoded | `04:D5E5` | `3D:FBE5` | Long call in Hotareeca release. |
| `3D:FBEA` | `EF D1 04` | encoded | `04:D1EF` | `3D:FBE9` | Long call in Hotareeca release. |
| `03:C9E7` | `EF D1 04` | encoded | `04:D1EF` | `03:C9E6` | Long call in Later conditional $1A request. |
| `03:D1D2` | `EF D1 04` | encoded | `04:D1EF` | `03:D1D1` | Long call in Later conditional $1A request. |
| `07:BDE8` | `67 B9 04` | encoded | `04:B967` | `07:BDE7` | Long call in Later conditional $1A request. |
| `13:DE30` | `EF D1 04` | encoded | `04:D1EF` | `13:DE2F` | Long call in Later conditional $1A request. |
| `13:EBDC` | `EF D1 04` | encoded | `04:D1EF` | `13:EBDB` | Long call in Later conditional $1A request. |
| `13:F3DA` | `EF D1 04` | encoded | `04:D1EF` | `13:F3D9` | Long call in Later conditional $1A request. |
| `39:9DE6` | `EF D1 04` | encoded | `04:D1EF` | `39:9DE5` | Long call in Later conditional $1A request. |
| `3F:E783` | `EF D1 04` | encoded | `04:D1EF` | `3F:E782` | Long call in Later conditional $1A request. |
| `07:93E7` | `EF D1 04` | encoded | `04:D1EF` | `07:93E6` | Long call in Stage request before removal. |
| `07:93ED` | `28 D9 02` | encoded | `02:D928` | `07:93EC` | Long tail in Stage request before removal. |
| `3C:C961` | `EF D1 04` | encoded | `04:D1EF` | `3C:C960` | Long call in Stage request before flag clearing. |
| `02:E99B` | `67 B9 04` | encoded | `04:B967` | `02:E99A` | Long call in Additional request $1A. |
| `05:950E` | `69 D1 04` | encoded | `04:D169` | `05:950D` | Long call in Additional request $2D. |
| `05:9B43` | `69 D1 04` | encoded | `04:D169` | `05:9B42` | Long call in Additional request $2E. |
| `05:AC5C` | `EF D1 04` | encoded | `04:D1EF` | `05:AC5B` | Long call in Additional request $22. |
| `07:95AD` | `EF D1 04` | encoded | `04:D1EF` | `07:95AC` | Long call in Additional request $1A. |
| `13:D758` | `EF D1 04` | encoded | `04:D1EF` | `13:D757` | Long call in Additional request $22. |
| `3C:B7AB` | `EF D1 04` | encoded | `04:D1EF` | `3C:B7AA` | Long call in Additional request $1A. |
| `3C:C62C` | `EF D1 04` | encoded | `04:D1EF` | `3C:C62B` | Long call in Additional request $1A. |
| `08:9663` | `EF D1 04` | encoded | `04:D1EF` | `08:9662` | Long call in Additional request $17. |
| `08:9672` | `28 D9 02` | encoded | `02:D928` | `08:9671` | Long tail in Additional request $17. |
| `13:C6D6` | `EF D1 04` | encoded | `04:D1EF` | `13:C6D5` | Long call in Additional request $1A. |
| `39:9503` | `E5 D5 04` | encoded | `04:D5E5` | `39:9502` | Long call in Additional request $19. |
| `39:950D` | `EF D1 04` | encoded | `04:D1EF` | `39:950C` | Long call in Additional request $19. |
| `3C:A630` | `E5 D5 04` | encoded | `04:D5E5` | `3C:A62F` | Long call in Additional request $1F. |
| `3C:A63A` | `EF D1 04` | encoded | `04:D1EF` | `3C:A639` | Long call in Additional request $1F. |
| `03:AED6` | `49 8E 04` | encoded | `04:8E49` | `03:AED5` | Long call in Long replacement after deactivation. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:84BC

Long entry and direct page isolation

```asm
; Source    M   X   Instruction       Interpretation
00:84BC   8   8   PHP               ; The supplied callers enter in byte mode. Save P before widening A.
00:84BD   8   8   REP #$20
00:84BF  16   8   PHD               ; Preserve the caller direct page, then temporarily use page zero.
00:84C0  16   8   PEA $0000
00:84C3  16   8   PLD
00:84C4  16   8   JSR $84CA         ; Near call in bank $00. Its first instruction narrows A again.
```

### 00:84C7

Restore the caller context

```asm
; Source    M   X   Instruction       Interpretation
00:84C7   8   8   PLD               ; The traced service exits with byte widths. Restore the previous D.
00:84C8   8   8   PLP               ; Restore the original flags including carry, Z, M and X. This restores no register values.
```

### 00:84C9

Long return

```asm
; Source    M   X   Instruction       Interpretation
00:84C9   8   8   RTL               ; Return using the bank saved by JSL, or the outstanding long frame for a JML tail.
```

### 00:84CA

Near entry and inhibition

```asm
; Source    M   X   Instruction       Interpretation
00:84CA  16   8   SEP #$20          ; The wrapper arrives M16, direct callers can arrive M8. Only the low accumulator byte is the request. This path never changes DBR.
00:84CC   8   8   PHA               ; Save the request across the global flag check.
00:84CD   8   8   LDA $1FB2
00:84D0   8   8   BIT #$03
00:84D2   8   8   BEQ $00:84D6      ; Continue only if both low bits of $1FB2 are zero.
00:84D4   8   8   PLA               ; Suppressed requests restore A and return without touching the command cache, queue or index registers.
00:84D5   8   8   RTS
```

### 00:84D6

Resolve the selector and cache a nonzero header

```asm
; Source    M   X   Instruction       Interpretation
00:84D6   8   8   PLA
00:84D7   8   8   SEP #$30          ; Use byte-sized X and Y. For a wide-index caller this discards both high bytes.
00:84D9   8   8   TAY
00:84DA   8   8   LDA $8077,Y       ; Index the first byte lookup with A. DBR $06 is assumed from the startup path.
00:84DD   8   8   TAY
00:84DE   8   8   LDA $8087,Y       ; Use the result as a byte offset into the second lookup. X has not been loaded here.
00:84E1   8   8   BEQ $00:84F1      ; A zero header takes the separate X-based route.
00:84E3   8   8   PHA               ; Save the nonzero header while the prefix loop runs.
00:84E4   8   8   JSR $84FD
00:84E7   8   8   PLA
00:84E8   8   8   STA $7EFFFD       ; Both a nonzero header and an unequal X fallback update the cache.
00:84EC   8   8   LDY #$FA          ; Select control mode $FA.
00:84EE   8   8   JMP $83D5         ; Tail transfer to the CPU command service. Its RTS returns directly to the caller of $84CA.
```

### 00:84F1

Zero header and cache comparison

```asm
; Source    M   X   Instruction       Interpretation
00:84F1   8   8   TXA               ; A becomes the low byte of incoming X. Neither TAY nor the intervening loads assigned X.
00:84F2   8   8   CMP $7EFFFD
00:84F6   8   8   BNE $00:84E8      ; An unequal X goes directly to the cache store with A still equal to X. The prefix loop is skipped.
00:84F8   8   8   LDA #$FB          ; An equal X instead queues control byte $FB with parameter zero. The cache is unchanged.
00:84FA   8   8   JMP $8579         ; The queue RTS consumes the near call frame.
```

### 00:84FD

Nonzero-header prefix loop

```asm
; Source    M   X   Instruction       Interpretation
00:84FD   8   8   LDA $8088,Y       ; The first prefix byte is read one byte past the selected header.
00:8500   8   8   CMP #$FF
00:8502   8   8   BEQ $00:850E      ; Stop before the $FF sentinel. The loop has no explicit length guard.
00:8504   8   8   PHY               ; Keep the byte cursor across the nested service.
00:8505   8   8   LDY #$F9
00:8507   8   8   JSR $83D5         ; Use mode $F9 for each prefix.
00:850A   8   8   PLY
00:850B   8   8   INY               ; Increment Y in byte mode. The cursor can wrap modulo 256.
00:850C   8   8   BRA $00:84FD
```

### 00:850E

Return from the prefix scan

```asm
; Source    M   X   Instruction       Interpretation
00:850E   8   8   RTS               ; The saved header remains on the caller stack until $84E7.
```

### 00:83D5

Control-service entry

```asm
; Source    M   X   Instruction       Interpretation
00:83D5   8   8   STY $02           ; Save the byte mode at absolute $0002 because D is zero here.
00:83D7   8   8   REP #$30
00:83D9  16  16   AND #$00FF        ; Isolate the byte selector. ASL on the zero-extended word clears carry.
00:83DC  16  16   STA $00
00:83DE  16  16   ASL A
00:83DF  16  16   ADC $00           ; Form a three-byte record index for the internal service in binary mode. Payload lookup and transfer are excluded.
00:83E1  16  16   TAX
```

### 00:83FA

Control-service queue reset and gate

```asm
; Source    M   X   Instruction       Interpretation
00:83FA   8  16   TXA               ; M8 takes the low byte of three times the selector. Only selector zero makes that byte zero.
00:83FB   8  16   BEQ $00:8425      ; Zero skips the queue reset and the first wait.
00:83FD   8  16   LDX #$001F
00:8400   8  16   STZ $09A2,X       ; A nonzero selector clears all 32 bytes from $09A2 through $09C1, descending.
00:8403   8  16   DEX
00:8404   8  16   BPL $00:8400
00:8406   8  16   STZ $09D3         ; Reset write and read indices together.
00:8409   8  16   STZ $09D4
00:840C   8  16   LDA $7EFFFE
00:8410   8  16   CMP $2142
00:8413   8  16   BNE $00:8410      ; Wait for the control port to match $7E:FFFE. There is no timeout in this loop.
00:8415   8  16   LDA $02
00:8417   8  16   CMP #$F9
00:8419   8  16   BEQ $00:8422      ; The two modes from this service both take the accepted branch.
00:841B   8  16   CMP #$FA
00:841D   8  16   BEQ $00:8422
00:841F   8  16   JMP $80F5         ; The fallback jump requires another mode.
```

### 00:8422

Command acknowledgement

```asm
; Source    M   X   Instruction       Interpretation
00:8422   8  16   STA $2140         ; Write the selected mode.
00:8425   8  16   REP #$20          ; The zero-selector branch enters here. Compare the full status word.
00:8427  16  16   LDA #$BBAA
00:842A  16  16   CMP $2140
00:842D  16  16   SEP #$20
00:842F   8  16   BNE $00:8415      ; Retry the mode selection on mismatch.
00:8431   8  16   LDA #$CC
00:8433   8  16   BRA $00:8469      ; The remaining transfer internals are outside the control review.
```

### 00:84AC

Control-service terminal path

```asm
; Source    M   X   Instruction       Interpretation
00:84AC   8  16   CMP $2140
00:84AF   8  16   BNE $00:84AC      ; Wait for acknowledgement.
00:84B1   8  16   BVS $00:8435      ; Set overflow continues the service. Clear takes the terminal path.
00:84B3   8  16   SEP #$30          ; Narrow both registers before returning. This permits the one-byte PLY at $850A.
00:84B5   8   8   LDA #$01
00:84B7   8   8   STA $7EFFFE       ; Reset the handshake byte to one and return A = 1.
00:84BB   8   8   RTS
```

### 00:8579

Queue one two-byte command

```asm
; Source    M   X   Instruction       Interpretation
00:8579   8   8   SEP #$30
00:857B   8   8   LDY #$00          ; The equal-cache route supplies no parameter, so Y becomes zero.
00:857D   8   8   LDX $09D3         ; Use the current write index. The alternate entry at $857D can supply a parameter.
00:8580   8   8   STA $09A2,X       ; Write control byte followed by parameter.
00:8583   8   8   TYA
00:8584   8   8   STA $09A3,X
00:8587   8   8   INX
00:8588   8   8   INX
00:8589   8   8   TXA
00:858A   8   8   AND #$1E          ; Advance by two and wrap with mask $1E. A contains the new write offset.
00:858C   8   8   STA $09D3         ; Publish only after both stores. This producer has no full-queue comparison.
00:858F   8   8   RTS
```

### 00:825A

Cache seed

```asm
; Source    M   X   Instruction       Interpretation
00:825A   8   8   LDA #$FF          ; This setup path writes $FF to two adjacent bytes, including the comparison cache at $7E:FFFD.
00:825C   8   8   STA $7EFFFC
00:8260   8   8   STA $7EFFFD
```

### 00:8226

One source of inhibition

```asm
; Source    M   X   Instruction       Interpretation
00:8226   8   8   SEP #$20
00:8228   8   8   LDA #$01
00:822A   8   8   TRB $1FB2         ; Clear bit zero without changing bit one or the upper six bits.
00:822D   8   8   LDA $00AF
00:8230   8   8   BIT #$80
00:8232   8   8   BEQ $00:8239      ; Leave bit zero clear if $00AF bit 7 is clear.
00:8234   8   8   LDA #$01
00:8236   8   8   TSB $1FB2         ; Otherwise set bit zero and inhibit the shared service.
```

### 00:850F

Distinct direct mode entry

```asm
; Source    M   X   Instruction       Interpretation
00:850F   8   8   PHD               ; This neighbor preserves D but does not wrap its work in PHP and PLP.
00:8510   8   8   PEA $0000
00:8513   8   8   PLD
00:8514   8   8   LDY #$F9          ; Issue mode $F9 without the $84CA flag guard. Toxic Seahorse calls this before its conditional $84BC request.
00:8516   8   8   JSR $83D5
00:8519   8   8   PLD
00:851A   8   8   RTL
```

### 00:851B

Related parameterized command entry

```asm
; Source    M   X   Instruction       Interpretation
00:851B   8   8   PHP
00:851C   8   8   REP #$20
00:851E  16   8   PHD
00:851F  16   8   PEA $0000
00:8522  16   8   PLD
00:8523  16   8   STY $04           ; Save Y at page-zero +$04 before the related request.
00:8525  16   8   JSR $852B         ; Enter the distinct near routine at $852B.
```

### 00:8528

Restore D and P after the parameterized call

```asm
; Source    M   X   Instruction       Interpretation
00:8528   8   8   PLD               ; The related service also restores D before P.
00:8529   8   8   PLP
```

### 00:852A

Return from the parameterized entry

```asm
; Source    M   X   Instruction       Interpretation
00:852A   8   8   RTL               ; Its caller frame is separate from the $84BC entry.
```

### 00:852B

Related cache writer

```asm
; Source    M   X   Instruction       Interpretation
00:852B  16   8   SEP #$30
00:852D   8   8   TAY
00:852E   8   8   LDA $8077,Y
00:8531   8   8   TAY
00:8532   8   8   LDA $8087,Y
00:8535   8   8   BEQ $00:8547
00:8537   8   8   PHA
00:8538   8   8   JSR $84FD         ; Shares the prefix loop.
00:853B   8   8   PLA
00:853C   8   8   STA $7EFFFD       ; Shares $7E:FFFD with the reviewed entry. Its prior value need not originate at $84E8.
00:8540   8   8   LDY $04           ; Read the saved parameter and queue $F5 through the entry that keeps Y.
00:8542   8   8   LDA #$F5
00:8544   8   8   JMP $857D
```

### 00:8547

Related zero-header route

```asm
; Source    M   X   Instruction       Interpretation
00:8547   8   8   TXA               ; This variant also compares X, with a parameterized $F5 queue action in either case.
00:8548   8   8   CMP $7EFFFD
00:854C   8   8   BNE $00:853C
00:854E   8   8   LDY $04
00:8550   8   8   LDA #$F5
00:8552   8   8   JMP $857D
```

### 00:801A

Placement of the deferred command consumer

```asm
; Source    M   X   Instruction       Interpretation
00:801A   8   8   LDA #$08
00:801C   8   8   PHA
00:801D   8   8   PLB               ; Select bank $08 for the copy source.
00:801E   8   8   REP #$30
00:8020  16  16   LDA #$8623
00:8023  16  16   SEC
00:8024  16  16   SBC #$8000
00:8027  16  16   AND #$FFFE        ; Round the final offset down to $0622.
00:802A  16  16   TAX
00:802B  16  16   LDA $8000,X       ; Copy words in descending order, including the routine stored at $08:8409.
00:802E  16  16   STA $7E2000,X     ; Destination base $7E:2000 puts that routine at $7E:2409.
00:8032  16  16   DEX
00:8033  16  16   DEX
00:8034  16  16   BPL $00:802B
00:8036  16  16   SEP #$30
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Startup then installs DBR $06 for normal code and table reads.
```

### 08:8000

NMI gate, ROM source for runtime $7E:2000

Executed from `7E:2000` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8000  7E:2000   8   8   REP #$38          ; Interrupted widths can vary. REP normalizes both before saving registers and clears decimal mode.
08:8002  7E:2002  16  16   PHA
08:8003  7E:2003  16  16   PHX
08:8004  7E:2004  16  16   PHY
08:8005  7E:2005  16  16   PHD
08:8006  7E:2006  16  16   PHB
08:8007  7E:2007  16  16   LDA #$0000
08:800A  7E:200A  16  16   TCD               ; Set D to zero.
08:800B  7E:200B  16  16   SEP #$30
08:800D  7E:200D   8   8   LDA #$06
08:800F  7E:200F   8   8   PHA
08:8010  7E:2010   8   8   PLB               ; Use DBR $06 for the low WRAM and port mirrors.
08:8011  7E:2011   8   8   STZ $1E18
08:8014  7E:2014   8   8   INC $09CF
08:8017  7E:2017   8   8   LDA $4210
08:801A  7E:201A   8   8   LDA #$01
08:801C  7E:201C   8   8   STA $4200
08:801F  7E:201F   8   8   LDA #$80
08:8021  7E:2021   8   8   STA $2100
08:8024  7E:2024   8   8   JSR $22E0         ; The display call is also in bank $7E.
08:8027  7E:2027   8   8   LDA $09CE
08:802A  7E:202A   8   8   ORA $09D0
08:802D  7E:202D   8   8   BNE $08:8032      ; Skip the command consumer if either $09CE or $09D0 is nonzero after the display call.
08:802F  7E:202F   8   8   JSR $2409         ; Runtime $7E:202F calls $7E:2409. The instruction is stored at $08:802F.
```

### 08:8409

Consumer entry, ROM source for runtime $7E:2409

Executed from `7E:2409` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8409  7E:2409   8   8   SEP #$30          ; Use byte widths throughout the consumer.
08:840B  7E:240B   8   8   LDX $09D4
08:840E  7E:240E   8   8   CPX $09D3
08:8411  7E:2411   8   8   BEQ $08:844D      ; Read and write indices equal means no record to service.
08:8413  7E:2413   8   8   LDA $2142
08:8416  7E:2416   8   8   CMP $7EFFFE
08:841A  7E:241A   8   8   BNE $08:844D      ; On a handshake mismatch return immediately without advancing the index.
08:841C  7E:241C   8   8   INC A
08:841D  7E:241D   8   8   STA $7EFFFE       ; Increment the expected byte modulo 256.
08:8421  7E:2421   8   8   LDY $09A3,X
08:8424  7E:2424   8   8   STY $2141         ; Write the parameter before testing the command class.
08:8427  7E:2427   8   8   LDA $09A2,X
08:842A  7E:242A   8   8   CMP #$F0
08:842C  7E:242C   8   8   BCC $08:8442      ; Below $F0, skip the two extra control stores.
08:842E  7E:242E   8   8   CMP #$FE
08:8430  7E:2430   8   8   BCC $08:843C      ; The reviewed $FB command is in the unsigned $F0 through $FD interval.
08:8432  7E:2432   8   8   STZ $2142
08:8435  7E:2435   8   8   LDY #$02          ; Only $FE and $FF force the extra parameter to two.
08:8437  7E:2437   8   8   STY $2143
08:843A  7E:243A   8   8   BRA $08:8442
```

### 08:843C

Consumer commit, ROM source for runtime $7E:243C

Executed from `7E:243C` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:843C  7E:243C   8   8   STZ $2142
08:843F  7E:243F   8   8   STY $2143         ; For $FB this parameter is zero.
08:8442  7E:2442   8   8   STA $2140         ; Publish the command after its parameter and class-specific writes.
08:8445  7E:2445   8   8   INX
08:8446  7E:2446   8   8   INX
08:8447  7E:2447   8   8   TXA
08:8448  7E:2448   8   8   AND #$1E
08:844A  7E:244A   8   8   STA $09D4         ; Advance the read index modulo 32. No second record is consumed in this call.
08:844D  7E:244D   8   8   RTS
```

### 3D:FBA1

Hotareeca selector

```asm
; Source    M   X   Instruction       Interpretation
3D:FBA1   8   8   LDX $3A           ; Offset four in this bank-local table reaches the indexed request.
3D:FBA3   8   8   JMP ($FBA6,X)
```

### 3D:FBC1

Hotareeca release

```asm
; Source    M   X   Instruction       Interpretation
3D:FBC1   8   8   LDX $1FAE         ; Load both the table index and the possible zero-header fallback from the stage byte.
3D:FBC4   8   8   LDA $890B,X
3D:FBC7   8   8   JSL $0084BC       ; Send the indexed request.
3D:FBCB   8   8   STZ $0B           ; Regardless of inhibition clear the mode at the original direct page.
3D:FBCD   8   8   REP #$10          ; Only now widen the indices for the next call.
3D:FBCF   8  16   LDX #$00A0
3D:FBD2   8  16   LDY #$001C
3D:FBD5   8  16   JSL $01804A
3D:FBD9   8  16   SEP #$10
3D:FBDB   8   8   LDA #$81
3D:FBDD   8   8   TRB $1F5F
3D:FBE0   8   8   STZ $1F2C
3D:FBE3   8   8   LDA #$01
3D:FBE5   8   8   JSL $04D5E5
3D:FBE9   8   8   JSL $04D1EF
3D:FBED   8   8   JML $02D928       ; Exit through the actor release tail.
```

### 04:D8E1

Checkpoint transfer

```asm
; Source    M   X   Instruction       Interpretation
04:D8E1   8   8   LDA $8917         ; Fixed offset $0C in the same data bank table as the stage-indexed caller. This load does not put $0C in X.
04:D8E4   8   8   JSL $0084BC
04:D8E8   8   8   LDA #$01          ; Write checkpoint one, then transition byte $80 regardless of service path.
04:D8EA   8   8   STA $1FB5
04:D8ED   8   8   LDA #$80
04:D8EF   8   8   STA $1F36
04:D8F2   8   8   RTL
```

### 04:9DF0

Victory-state conditional request

```asm
; Source    M   X   Instruction       Interpretation
04:9DF0   8   8   LDA #$08
04:9DF2   8   8   STA $03           ; Commit phase eight before the optional service.
04:9DF4   8   8   LDA $001F39
04:9DF8   8   8   BEQ $04:9E17      ; A zero global gate skips the request.
04:9DFA   8   8   LDA $1FAF
04:9DFD   8   8   CMP #$05
04:9DFF   8   8   BEQ $04:9E17      ; Also skip room value five.
04:9E01   8   8   LDA $1FAE
04:9E04   8   8   CMP #$0C
04:9E06   8   8   BEQ $04:9E17      ; Stage $0C is excluded first.
04:9E08   8   8   CMP #$09
04:9E0A   8   8   BCS $04:9E11      ; Other unsigned stages at least nine bypass the $1FD5 suppression test.
04:9E0C   8   8   LDA $1FD5
04:9E0F   8   8   BNE $04:9E17      ; On lower stages require $1FD5 zero.
04:9E11   8   8   LDA #$24
04:9E13   8   8   JSL $0084BC       ; Request $24, then return without testing the result.
04:9E17   8   8   RTS
```

### 05:A895

First pilot table

```asm
; Source    M   X   Instruction       Interpretation
05:A895   8   8   LDA $3C
05:A897   8   8   BNE $05:A8A5      ; Nonzero +$3C selects the other table.
05:A899   8   8   LDA $1FAE
05:A89C   8   8   CMP #$09
05:A89E   8   8   BNE $05:A8A5      ; The first table requires stage nine.
05:A8A0   8   8   LDX $3A
05:A8A2   8   8   JMP ($A8AA,X)     ; Even offset $0C selects the same exit in either table.
```

### 05:A8A5

Second pilot table

```asm
; Source    M   X   Instruction       Interpretation
05:A8A5   8   8   LDX $3A           ; The selector byte is already a byte offset.
05:A8A7   8   8   JMP ($A8B8,X)
```

### 05:AA23

Pilot wait

```asm
; Source    M   X   Instruction       Interpretation
05:AA23   8   8   LDA $0040         ; The absolute byte $0040 must reach zero before the request.
05:AA26   8   8   BEQ $05:AA29
05:AA28   8   8   RTL
```

### 05:AA29

Pilot release

```asm
; Source    M   X   Instruction       Interpretation
05:AA29   8   8   LDA #$2C
05:AA2B   8   8   JSL $0084BC       ; Issue $2C.
05:AA2F   8   8   JSL $04D1EF       ; Run the player helper unconditionally and remove the current actor through JML.
05:AA33   8   8   JML $02D928
```

### 00:C203

Stage Select direct page

```asm
; Source    M   X   Instruction       Interpretation
00:C203   8   8   PHD               ; The selector page is $1E58. Phase zero enters the initialization routine.
00:C204   8   8   PEA $1E58
00:C207   8   8   PLD
00:C208   8   8   LDX $01
00:C20A   8   8   JSR ($C228,X)
00:C20D   8   8   PLD
```

### 00:C236

Initial ownership count

```asm
; Source    M   X   Instruction       Interpretation
00:C236   8   8   JSR $8841         ; This earlier call uses D = 0. The later count at $C2CC uses the restored selector page.
00:C239   8   8   PHD
00:C23A   8   8   PEA $0000
00:C23D   8   8   PLD
00:C23E   8   8   JSL $038063
```

### 00:C2C7

Stage Select partial inventory

```asm
; Source    M   X   Instruction       Interpretation
00:C2C7   8   8   LDA $1FD6
00:C2CA   8   8   STA $29           ; Retain the saved cursor unless all eight ownership bits are set.
00:C2CC   8   8   JSL $038063       ; Count into D+$2C. X returns $FE on either outcome.
00:C2D0   8   8   BEQ $00:C2DA      ; Test the counter result before calling the command service.
00:C2D2   8   8   LDA #$1D
00:C2D4   8   8   JSL $0084BC       ; Request $1D. The implicit X input remains $FE.
00:C2D8   8   8   BRA $00:C2E4
```

### 00:C2DA

Stage Select full inventory

```asm
; Source    M   X   Instruction       Interpretation
00:C2DA   8   8   LDA #$3F
00:C2DC   8   8   STA $29           ; Override the cursor with record byte offset $3F.
00:C2DE   8   8   LDA #$23
00:C2E0   8   8   JSL $0084BC       ; Request $23, still with X = $FE.
```

### 00:C2E4

Selector common continuation

```asm
; Source    M   X   Instruction       Interpretation
00:C2E4   8   8   LDA #$FF          ; Reset the prior cursor, clear transition fields and advance phase without inspecting A or carry.
00:C2E6   8   8   STA $2A
00:C2E8   8   8   STZ $2E
00:C2EA   8   8   STZ $2B
00:C2EC   8   8   STZ $1F57
00:C2EF   8   8   STZ $1F58
00:C2F2   8   8   LDA #$02
00:C2F4   8   8   STA $01
00:C2F6   8   8   STZ $02
00:C2F8   8   8   STZ $03
00:C2FA   8   8   RTS
```

### 03:8063

Prove the Stage Select X input

```asm
; Source    M   X   Instruction       Interpretation
03:8063   8   8   SEP #$30
03:8065   8   8   LDA #$00
03:8067   8   8   LDX #$0E          ; Read eight bytes in reverse order from offsets $0E through zero, stride two.
03:8069   8   8   BIT $1FBC,X
03:806C   8   8   BVC $03:806F      ; Count bit 6 via V.
03:806E   8   8   INC A
03:806F   8   8   DEX
03:8070   8   8   DEX
03:8071   8   8   BPL $03:8069      ; After processing offset zero both DEX instructions execute, leaving X = $FE.
03:8073   8   8   STA $2C
03:8075   8   8   CMP #$08          ; Return Z for exactly eight. The subsequent equality branch uses this compare.
03:8077   8   8   RTL
```

### 13:E500

Toxic Seahorse stage-dependent route

```asm
; Source    M   X   Instruction       Interpretation
13:E500   8   8   LDA #$5E
13:E502   8   8   JSL $00850F       ; An independent mode $F9 call precedes the global test. It can already affect the queue.
13:E506   8   8   LDA $001F39
13:E50A   8   8   BEQ $13:E512      ; Skip only the $27 request when the gate is zero.
13:E50C   8   8   LDA #$27
13:E50E   8   8   JSL $0084BC
13:E512   8   8   JSL $04D8CF       ; This fresh comparison supplies flags for the next branch.
13:E516   8   8   BNE $13:E521      ; Only stage $0C reaches the value-seven handoff.
13:E518   8   8   LDA #$07
13:E51A   8   8   STA $1F18
13:E51D   8   8   JSL $00B1DC
13:E521   8   8   RTL
```

### 13:E629

Toxic Seahorse timed setup

```asm
; Source    M   X   Instruction       Interpretation
13:E629   8   8   JSR $E91A
13:E62C   8   8   LDA #$1E
13:E62E   8   8   STA $39           ; Seed the local byte timer with 30.
13:E630   8   8   JSL $04D1EF       ; Apply the separate player helper first.
13:E634   8   8   LDA $001F39
13:E638   8   8   BEQ $13:E640      ; Skip $1A on a zero gate, then return in either case.
13:E63A   8   8   LDA #$1A
13:E63C   8   8   JSL $0084BC
13:E640   8   8   RTS
```

### 04:D8CF

Fresh stage comparison

```asm
; Source    M   X   Instruction       Interpretation
04:D8CF   8   8   LDA $1FAE         ; Return Z for stage $0C. This comparison supersedes the restored service flags.
04:D8D2   8   8   CMP #$0C
04:D8D4   8   8   RTL
```

### 05:8F53

First timed actor progress

```asm
; Source    M   X   Instruction       Interpretation
05:8F53   8   8   DEC $39
05:8F55   8   8   BNE $05:8F8D      ; A nonzero post-decrement timer returns immediately.
05:8F57   8   8   LDA #$02
05:8F59   8   8   STA $39           ; Reload two before testing progress.
05:8F5B   8   8   LDA $27
05:8F5D   8   8   AND #$7F
05:8F5F   8   8   CMP #$20
05:8F61   8   8   BEQ $05:8F6F      ; Equality with $20 after masking bit 7 reaches the completion request.
05:8F63   8   8   INC A
05:8F64   8   8   ORA #$80
05:8F66   8   8   STA $27           ; Otherwise advance by one, set bit 7 and use a separate queue writer.
05:8F68   8   8   LDA #$15
05:8F6A   8   8   JSL $01802B
05:8F6E   8   8   RTS
```

### 05:8F6F

First timed actor completion

```asm
; Source    M   X   Instruction       Interpretation
05:8F6F   8   8   LDA #$02
05:8F71   8   8   STA $01           ; Commit main state two and reset the two nested bytes.
05:8F73   8   8   STZ $02
05:8F75   8   8   STZ $03
05:8F77   8   8   LDA $28
05:8F79   8   8   STA $1F57         ; Copy actor +$28 to $1F57.
05:8F7C   8   8   LDA #$0A
05:8F7E   8   8   STA $39           ; Replace the two-tick reload with ten.
05:8F80   8   8   JSR $92FC
05:8F83   8   8   JSL $04D1EF       ; Run the common player helper after the local setup.
05:8F87   8   8   LDA #$22
05:8F89   8   8   JSL $0084BC       ; Request $22 then RTS.
05:8F8D   8   8   RTS
```

### 07:90E5

Second timed actor progress

```asm
; Source    M   X   Instruction       Interpretation
07:90E5   8   8   DEC $39
07:90E7   8   8   BNE $07:9115      ; Same post-decrement gate and two-tick reload.
07:90E9   8   8   LDA #$02
07:90EB   8   8   STA $39
07:90ED   8   8   LDA $27
07:90EF   8   8   AND #$7F
07:90F1   8   8   CMP #$20
07:90F3   8   8   BEQ $07:9101      ; On masked $20, branch to the state change.
07:90F5   8   8   INC A
07:90F6   8   8   ORA #$80
07:90F8   8   8   STA $27
07:90FA   8   8   LDA #$15
07:90FC   8   8   JSL $01802B       ; The increment path uses the independent queue writer.
07:9100   8   8   RTS
```

### 07:9101

Second timed actor completion

```asm
; Source    M   X   Instruction       Interpretation
07:9101   8   8   LDA #$02
07:9103   8   8   STA $01           ; Select state two and clear the nested bytes.
07:9105   8   8   STZ $02
07:9107   8   8   STZ $03
07:9109   8   8   STZ $3D           ; Also clear +$3D. This route leaves the two-tick reload in +$39.
07:910B   8   8   JSL $04D1EF
07:910F   8   8   LDA #$1A
07:9111   8   8   JSL $0084BC       ; Request $1A and return directly.
07:9115   8   8   RTS
```

### 04:D1EF

Player helper gate

```asm
; Source    M   X   Instruction       Interpretation
04:D1EF   8   8   LDA $09DA         ; Only player value $1E continues. It has no index-register writes.
04:D1F2   8   8   CMP #$1E
04:D1F4   8   8   BEQ $04:D1F7
04:D1F6   8   8   RTL
```

### 04:D1F7

Player helper normal branch

```asm
; Source    M   X   Instruction       Interpretation
04:D1F7   8   8   LDA $0A7D         ; Bit 4 redirects to the short alternate route. Otherwise update player bytes and return.
04:D1FA   8   8   BIT #$10
04:D1FC   8   8   BNE $04:D211
04:D1FE   8   8   LDA #$80
04:D200   8   8   STA $0A7B
04:D203   8   8   LDA #$80
04:D205   8   8   TRB $0A7D
04:D208   8   8   STZ $0A46
04:D20B   8   8   LDA #$20
04:D20D   8   8   TRB $0A7D
04:D210   8   8   RTL
```

### 04:D211

Player helper alternate branch

```asm
; Source    M   X   Instruction       Interpretation
04:D211   8   8   LDA #$40          ; Set bit 6 at $0A84 and return.
04:D213   8   8   TSB $0A84
04:D216   8   8   RTL
```

### 01:802B

Independent request producer

```asm
; Source    M   X   Instruction       Interpretation
01:802B   8   8   PHX               ; Save X and Y across the common progress cue.
01:802C   8   8   PHY
01:802D   8   8   PHP
01:802E   8   8   SEP #$10
01:8030   8   8   LDY #$00
01:8032   8   8   SEP #$31
01:8034   8   8   LDX $09D3         ; This producer shares the write offset and the same two-byte records.
01:8037   8   8   STA $09A2,X
01:803A   8   8   TYA
01:803B   8   8   STA $09A3,X
01:803E   8   8   INX
01:803F   8   8   INX
01:8040   8   8   TXA
01:8041   8   8   AND #$1E
01:8043   8   8   STA $09D3         ; Wrap the new cursor by the same $1E mask.
01:8046   8   8   PLP
```

### 01:8047

Return from the independent producer

```asm
; Source    M   X   Instruction       Interpretation
01:8047   8   8   PLY               ; Restore indices in the original widths before RTL.
01:8048   8   8   PLX
01:8049   8   8   RTL
```

### 03:C8CB

Independent precursor and optional $27

```asm
; Source    M   X   Instruction       Interpretation
03:C8CB   8   8   LDA #$5F
03:C8CD   8   8   JSL $00850F       ; Call the separate direct mode service before checking the gate.
03:C8D1   8   8   LDA $001F39
03:C8D5   8   8   BEQ $03:C8DD      ; Zero skips six bytes, leaving the following stage test reachable.
03:C8D7   8   8   LDA #$27
03:C8D9   8   8   JSL $0084BC       ; The conditional call consumes selector $27.
```

### 03:C8DD

Intervening local service

```asm
; Source    M   X   Instruction       Interpretation
03:C8DD   8   8   JSR $CFD9         ; This local call also runs if the command was inhibited.
```

### 03:C8E0

Stage test after the optional command

```asm
; Source    M   X   Instruction       Interpretation
03:C8E0   8   8   JSL $04D8CF       ; Recheck stage $0C here. The command result does not control the branch.
03:C8E4   8   8   BNE $03:C8EF      ; Here inequality skips the handoff.
03:C8E6   8   8   LDA #$05
03:C8E8   8   8   STA $1F18         ; Commit $05 to the separate route byte.
03:C8EB   8   8   JSL $00B1DC
03:C8EF   8   8   RTL
```

### 03:D0B1

Independent precursor and optional $27

```asm
; Source    M   X   Instruction       Interpretation
03:D0B1   8   8   LDA #$5B
03:D0B3   8   8   JSL $00850F       ; Call the separate direct mode service before checking the gate.
03:D0B7   8   8   LDA $001F39
03:D0BB   8   8   BEQ $03:D0C3      ; Zero skips six bytes, leaving the following stage test reachable.
03:D0BD   8   8   LDA #$27
03:D0BF   8   8   JSL $0084BC       ; The conditional call consumes selector $27.
```

### 03:D0C3

Stage test after the optional command

```asm
; Source    M   X   Instruction       Interpretation
03:D0C3   8   8   LDA $1FAE         ; Recheck stage $0C here. The command result does not control the branch.
03:D0C6   8   8   CMP #$0C
03:D0C8   8   8   BNE $03:D0D3      ; Here inequality skips the handoff.
03:D0CA   8   8   LDA #$09
03:D0CC   8   8   STA $1F18         ; Commit $09 to the separate route byte.
03:D0CF   8   8   JML $00B1DC
```

### 03:D0D3

Skipped transition

```asm
; Source    M   X   Instruction       Interpretation
03:D0D3   8   8   RTL               ; Return instead of taking the long transfer.
```

### 07:BC7D

Independent precursor and optional $27

```asm
; Source    M   X   Instruction       Interpretation
07:BC7D   8   8   LDA #$58
07:BC7F   8   8   JSL $00850F       ; Call the separate direct mode service before checking the gate.
07:BC83   8   8   LDA $001F39
07:BC87   8   8   BEQ $07:BC8F      ; Zero skips six bytes, leaving the following stage test reachable.
07:BC89   8   8   LDA #$27
07:BC8B   8   8   JSL $0084BC       ; The conditional call consumes selector $27.
```

### 07:BC8F

Stage test after the optional command

```asm
; Source    M   X   Instruction       Interpretation
07:BC8F   8   8   JSL $04D8CF       ; Recheck stage $0C here. The command result does not control the branch.
07:BC93   8   8   BEQ $07:BC9E      ; Here equality skips the handoff.
07:BC95   8   8   LDA #$05
07:BC97   8   8   STA $1F18         ; Commit $05 to the separate route byte.
07:BC9A   8   8   JSL $00B1DC
07:BC9E   8   8   RTS
```

### 13:DD0F

Independent precursor and optional $27

```asm
; Source    M   X   Instruction       Interpretation
13:DD0F   8   8   LDA #$59
13:DD11   8   8   JSL $00850F       ; Call the separate direct mode service before checking the gate.
13:DD15   8   8   LDA $001F39
13:DD19   8   8   BEQ $13:DD21      ; Zero skips six bytes, leaving the following stage test reachable.
13:DD1B   8   8   LDA #$27
13:DD1D   8   8   JSL $0084BC       ; The conditional call consumes selector $27.
```

### 13:DD21

Stage test after the optional command

```asm
; Source    M   X   Instruction       Interpretation
13:DD21   8   8   JSL $04D8CF       ; Recheck stage $0C here. The command result does not control the branch.
13:DD25   8   8   BNE $13:DD30      ; Here inequality skips the handoff.
13:DD27   8   8   LDA #$0B
13:DD29   8   8   STA $1F18         ; Commit $0B to the separate route byte.
13:DD2C   8   8   JSL $00B1DC
13:DD30   8   8   RTL
```

### 13:EAC9

Independent precursor and optional $27

```asm
; Source    M   X   Instruction       Interpretation
13:EAC9   8   8   LDA #$5C
13:EACB   8   8   JSL $00850F       ; Call the separate direct mode service before checking the gate.
13:EACF   8   8   LDA $001F39
13:EAD3   8   8   BEQ $13:EADB      ; Zero skips six bytes, leaving the following stage test reachable.
13:EAD5   8   8   LDA #$27
13:EAD7   8   8   JSL $0084BC       ; The conditional call consumes selector $27.
```

### 13:EADB

Stage test after the optional command

```asm
; Source    M   X   Instruction       Interpretation
13:EADB   8   8   JSL $04D8CF       ; Recheck stage $0C here. The command result does not control the branch.
13:EADF   8   8   BNE $13:EAEA      ; Here inequality skips the handoff.
13:EAE1   8   8   LDA #$08
13:EAE3   8   8   STA $1F18         ; Commit $08 to the separate route byte.
13:EAE6   8   8   JSL $00B1DC
13:EAEA   8   8   RTL
```

### 13:F2B0

Independent precursor and optional $27

```asm
; Source    M   X   Instruction       Interpretation
13:F2B0   8   8   LDA #$5A
13:F2B2   8   8   JSL $00850F       ; Call the separate direct mode service before checking the gate.
13:F2B6   8   8   LDA $001F39
13:F2BA   8   8   BEQ $13:F2C2      ; Zero skips six bytes, leaving the following stage test reachable.
13:F2BC   8   8   LDA #$27
13:F2BE   8   8   JSL $0084BC       ; The conditional call consumes selector $27.
```

### 13:F2C2

Intervening local service

```asm
; Source    M   X   Instruction       Interpretation
13:F2C2   8   8   JSR $FA13         ; This local call also runs if the command was inhibited.
```

### 13:F2C5

Stage test after the optional command

```asm
; Source    M   X   Instruction       Interpretation
13:F2C5   8   8   JSL $04D8CF       ; Recheck stage $0C here. The command result does not control the branch.
13:F2C9   8   8   BNE $13:F2D4      ; Here inequality skips the handoff.
13:F2CB   8   8   LDA #$06
13:F2CD   8   8   STA $1F18         ; Commit $06 to the separate route byte.
13:F2D0   8   8   JSL $00B1DC
13:F2D4   8   8   RTL
```

### 39:9CA5

Independent precursor and optional $27

```asm
; Source    M   X   Instruction       Interpretation
39:9CA5   8   8   LDA #$58
39:9CA7   8   8   JSL $00850F       ; Call the separate direct mode service before checking the gate.
39:9CAB   8   8   LDA $001F39
39:9CAF   8   8   BEQ $39:9CB7      ; Zero skips six bytes, leaving the following stage test reachable.
39:9CB1   8   8   LDA #$27
39:9CB3   8   8   JSL $0084BC       ; The conditional call consumes selector $27.
```

### 39:9CB7

Stage test after the optional command

```asm
; Source    M   X   Instruction       Interpretation
39:9CB7   8   8   JSL $04D8CF       ; Recheck stage $0C here. The command result does not control the branch.
39:9CBB   8   8   BNE $39:9CC6      ; Here inequality skips the handoff.
39:9CBD   8   8   LDA #$04
39:9CBF   8   8   STA $1F18         ; Commit $04 to the separate route byte.
39:9CC2   8   8   JSL $00B1DC
39:9CC6   8   8   RTL
```

### 3F:E652

Independent precursor and optional $27

```asm
; Source    M   X   Instruction       Interpretation
3F:E652   8   8   LDA #$5D
3F:E654   8   8   JSL $00850F       ; Call the separate direct mode service before checking the gate.
3F:E658   8   8   LDA $001F39
3F:E65C   8   8   BEQ $3F:E664      ; Zero skips six bytes, leaving the following stage test reachable.
3F:E65E   8   8   LDA #$27
3F:E660   8   8   JSL $0084BC       ; The conditional call consumes selector $27.
```

### 3F:E664

Stage test after the optional command

```asm
; Source    M   X   Instruction       Interpretation
3F:E664   8   8   LDA $1FAE         ; Recheck stage $0C here. The command result does not control the branch.
3F:E667   8   8   CMP #$0C
3F:E669   8   8   BNE $3F:E674      ; Here inequality skips the handoff.
3F:E66B   8   8   LDA #$0A
3F:E66D   8   8   STA $1F18         ; Commit $0A to the separate route byte.
3F:E670   8   8   JSL $00B1DC
3F:E674   8   8   RTL
```

### 03:C9E6

Later conditional $1A request

```asm
; Source    M   X   Instruction       Interpretation
03:C9E6   8   8   JSL $04D1EF       ; The preceding service completes before testing the global byte.
03:C9EA   8   8   LDA $001F39
03:C9EE   8   8   BEQ $03:C9F6      ; Zero skips the request.
03:C9F0   8   8   LDA #$1A
03:C9F2   8   8   JSL $0084BC
03:C9F6   8   8   RTS               ; Both branches reach the same immediate near return.
```

### 03:D1D1

Later conditional $1A request

```asm
; Source    M   X   Instruction       Interpretation
03:D1D1   8   8   JSL $04D1EF       ; The preceding service completes before testing the global byte.
03:D1D5   8   8   LDA $001F39
03:D1D9   8   8   BEQ $03:D1E1      ; Zero skips the request.
03:D1DB   8   8   LDA #$1A
03:D1DD   8   8   JSL $0084BC
03:D1E1   8   8   RTS               ; Both branches reach the same immediate near return.
```

### 07:BDE7

Later conditional $1A request

```asm
; Source    M   X   Instruction       Interpretation
07:BDE7   8   8   JSL $04B967       ; The preceding service completes before testing the global byte.
07:BDEB   8   8   LDA $001F39
07:BDEF   8   8   BEQ $07:BDF7      ; Zero skips the request.
07:BDF1   8   8   LDA #$1A
07:BDF3   8   8   JSL $0084BC
07:BDF7   8   8   REP #$21          ; Form camera X plus $10 using word arithmetic and explicitly clear carry.
07:BDF9  16   8   LDA $1E5D
07:BDFC  16   8   ADC #$0010
07:BDFF  16   8   STA $36
07:BE01  16   8   RTS
```

### 13:DE2F

Later conditional $1A request

```asm
; Source    M   X   Instruction       Interpretation
13:DE2F   8   8   JSL $04D1EF       ; The preceding service completes before testing the global byte.
13:DE33   8   8   LDA $001F39
13:DE37   8   8   BEQ $13:DE3F      ; Zero skips the request.
13:DE39   8   8   LDA #$1A
13:DE3B   8   8   JSL $0084BC
13:DE3F   8   8   RTS               ; Both branches reach the same immediate near return.
```

### 13:EBDB

Later conditional $1A request

```asm
; Source    M   X   Instruction       Interpretation
13:EBDB   8   8   JSL $04D1EF       ; The preceding service completes before testing the global byte.
13:EBDF   8   8   LDA $001F39
13:EBE3   8   8   BEQ $13:EBEB      ; Zero skips the request.
13:EBE5   8   8   LDA #$1A
13:EBE7   8   8   JSL $0084BC
13:EBEB   8   8   RTS               ; Both branches reach the same immediate near return.
```

### 13:F3D9

Later conditional $1A request

```asm
; Source    M   X   Instruction       Interpretation
13:F3D9   8   8   JSL $04D1EF       ; The preceding service completes before testing the global byte.
13:F3DD   8   8   LDA $001F39
13:F3E1   8   8   BEQ $13:F3E9      ; Zero skips the request.
13:F3E3   8   8   LDA #$1A
13:F3E5   8   8   JSL $0084BC
13:F3E9   8   8   RTS               ; Both branches reach the same immediate near return.
```

### 39:9DE5

Later conditional $1A request

```asm
; Source    M   X   Instruction       Interpretation
39:9DE5   8   8   JSL $04D1EF       ; The preceding service completes before testing the global byte.
39:9DE9   8   8   LDA $001F39
39:9DED   8   8   BEQ $39:9DF5      ; Zero skips the request.
39:9DEF   8   8   LDA #$1A
39:9DF1   8   8   JSL $0084BC
39:9DF5   8   8   RTS               ; Both branches reach the same immediate near return.
```

### 3F:E782

Later conditional $1A request

```asm
; Source    M   X   Instruction       Interpretation
3F:E782   8   8   JSL $04D1EF       ; The preceding service completes before testing the global byte.
3F:E786   8   8   LDA $001F39
3F:E78A   8   8   BEQ $3F:E792      ; Zero skips the request.
3F:E78C   8   8   LDA #$1A
3F:E78E   8   8   JSL $0084BC
3F:E792   8   8   RTS               ; Both branches reach the same immediate near return.
```

### 03:B34D

Additional stage-indexed release

```asm
; Source    M   X   Instruction       Interpretation
03:B34D   8   8   LDA #$C0
03:B34F   8   8   TSB $1FB2         ; The upper two bits set here do not inhibit the service by themselves.
03:B352   8   8   STZ $1F27
03:B355   8   8   STZ $00
03:B357   8   8   DEC $0A54
03:B35A   8   8   LDX $1FAE         ; Stage supplies the byte table index and possible X fallback.
03:B35D   8   8   LDA $890B,X
03:B360   8   8   JSL $0084BC
03:B364   8   8   LDA #$01          ; Continue by updating unrelated global flags.
03:B366   8   8   TRB $1F5F
03:B369   8   8   STZ $1F4F
```

### 07:93DC

Stage request before removal

```asm
; Source    M   X   Instruction       Interpretation
07:93DC   8   8   LDX $1FAE
07:93DF   8   8   LDA $890B,X       ; Read the indexed request.
07:93E2   8   8   JSL $0084BC
07:93E6   8   8   JSL $04D1EF       ; Continue through the player helper and the long removal tail.
07:93EA   8   8   SEP #$10
07:93EC   8   8   JML $02D928
```

### 3C:C954

Stage request before flag clearing

```asm
; Source    M   X   Instruction       Interpretation
3C:C954   8  16   SEP #$10          ; Narrow indices before loading stage.
3C:C956   8   8   LDX $1FAE
3C:C959   8   8   LDA $890B,X
3C:C95C   8   8   JSL $0084BC
3C:C960   8   8   JSL $04D1EF       ; Run the player helper before clearing flags.
3C:C964   8   8   LDA #$81
3C:C966   8   8   TRB $1F5F
```

### 00:A6C7

Additional request $28

```asm
; Source    M   X   Instruction       Interpretation
00:A6C7   8   8   LDA #$28          ; Load the request in byte mode.
00:A6C9   8   8   JSL $0084BC       ; The continuation switches D to $0D18 and increments the leading status.
00:A6CD   8   8   PEA $0D18
00:A6D0   8   8   PLD
00:A6D1   8   8   INC $00
```

### 00:AC48

Additional request $26

```asm
; Source    M   X   Instruction       Interpretation
00:AC48   8   8   LDA #$26          ; Load the request in byte mode.
00:AC4A   8   8   JSL $0084BC       ; Write $78 to +$DE before a local jump.
00:AC4E   8   8   LDA #$78
00:AC50   8   8   STA $DE
00:AC52   8   8   JMP $8669
```

### 00:AE4D

Additional request $2F

```asm
; Source    M   X   Instruction       Interpretation
00:AE4D   8   8   LDA #$2F          ; Load the request in byte mode.
00:AE4F   8   8   JSL $0084BC       ; Set +$D3 to two and clear +$D4.
00:AE53   8   8   LDA #$02
00:AE55   8   8   STA $D3
00:AE57   8   8   STZ $D4
```

### 00:BF9B

Additional request $20

```asm
; Source    M   X   Instruction       Interpretation
00:BF9B   8   8   PEA $0D18
00:BF9E   8   8   PLD
00:BF9F   8   8   LDA #$20          ; Load the request in byte mode.
00:BFA1   8   8   JSL $0084BC       ; Return to D = $0D18 and clear +$35.
00:BFA5   8   8   STZ $35
00:BFA7   8   8   LDA #$02
00:BFA9   8   8   STA $00D3
00:BFAC   8   8   RTS
```

### 00:EDA1

Additional request $1E

```asm
; Source    M   X   Instruction       Interpretation
00:EDA1   8   8   LDA #$1E          ; Load the request in byte mode.
00:EDA3   8   8   JSL $0084BC       ; Save D again and use page zero for the following $B47A call.
00:EDA7   8   8   PHD
00:EDA8   8   8   PEA $0000
00:EDAB   8   8   PLD
00:EDAC   8   8   LDY #$7C
00:EDAE   8   8   JSR $B47A
```

### 00:EF41

Additional request $1E

```asm
; Source    M   X   Instruction       Interpretation
00:EF41   8   8   LDA #$1E          ; Load the request in byte mode.
00:EF43   8   8   JSL $0084BC       ; Save D again and use page zero for the following $B47A call.
00:EF47   8   8   PHD
00:EF48   8   8   PEA $0000
00:EF4B   8   8   PLD
00:EF4C   8   8   LDY #$7C
00:EF4E   8   8   JSR $B47A
```

### 02:E804

Additional request $27

```asm
; Source    M   X   Instruction       Interpretation
02:E804   8   8   LDA $1F39
02:E807   8   8   BEQ $02:E80F
02:E809   8   8   LDA #$27          ; Load the request in byte mode.
02:E80B   8   8   JSL $0084BC       ; The short absolute $1F39 gate skips to state two.
02:E80F   8   8   LDA #$02
02:E811   8   8   STA $02
02:E813   8   8   RTL
```

### 02:E992

Additional request $1A

```asm
; Source    M   X   Instruction       Interpretation
02:E992   8   8   LDA #$1A          ; Load the request in byte mode.
02:E994   8   8   JSL $0084BC       ; Immediately replace A with selector zero and set substate six after initialization.
02:E998   8   8   LDA #$00
02:E99A   8   8   JSL $04B967
02:E99E   8   8   LDA #$06
02:E9A0   8   8   STA $02
```

### 05:950D

Additional request $2D

```asm
; Source    M   X   Instruction       Interpretation
05:950D   8   8   JSL $04D169
05:9511   8   8   LDA #$2D          ; Load the request in byte mode.
05:9513   8   8   JSL $0084BC       ; Follow $04:D169 and return directly.
05:9517   8   8   RTS
```

### 05:9B42

Additional request $2E

```asm
; Source    M   X   Instruction       Interpretation
05:9B42   8   8   JSL $04D169
05:9B46   8   8   LDA #$2E          ; Load the request in byte mode.
05:9B48   8   8   JSL $0084BC       ; Follow $04:D169 and return directly.
05:9B4C   8   8   RTS
```

### 05:9E30

Additional request $1B

```asm
; Source    M   X   Instruction       Interpretation
05:9E30   8   8   LDA #$1B          ; Load the request in byte mode.
05:9E32   8   8   JSL $0084BC       ; Seed local timer 30 and phase eight before RTL.
05:9E36   8   8   LDA #$1E
05:9E38   8   8   STA $39
05:9E3A   8   8   LDA #$08
05:9E3C   8   8   STA $3A
05:9E3E   8   8   RTL
```

### 05:AC5B

Additional request $22

```asm
; Source    M   X   Instruction       Interpretation
05:AC5B   8   8   JSL $04D1EF
05:AC5F   8   8   LDA #$22          ; Load the request in byte mode.
05:AC61   8   8   JSL $0084BC       ; Follow $04:D1EF and return directly.
05:AC65   8   8   RTS
```

### 07:95AC

Additional request $1A

```asm
; Source    M   X   Instruction       Interpretation
07:95AC   8   8   JSL $04D1EF
07:95B0   8   8   LDA #$1A          ; Load the request in byte mode.
07:95B2   8   8   JSL $0084BC       ; Follow $04:D1EF and return directly.
07:95B6   8   8   RTS
```

### 13:D757

Additional request $22

```asm
; Source    M   X   Instruction       Interpretation
13:D757   8   8   JSL $04D1EF
13:D75B   8   8   LDA #$22          ; Load the request in byte mode.
13:D75D   8   8   JSL $0084BC       ; Follow $04:D1EF and return directly.
13:D761   8   8   RTS
```

### 3C:B7AA

Additional request $1A

```asm
; Source    M   X   Instruction       Interpretation
3C:B7AA   8   8   JSL $04D1EF
3C:B7AE   8   8   LDA #$1A          ; Load the request in byte mode.
3C:B7B0   8   8   JSL $0084BC       ; Follow $04:D1EF and return directly.
3C:B7B4   8   8   RTS
```

### 3C:C62B

Additional request $1A

```asm
; Source    M   X   Instruction       Interpretation
3C:C62B   8   8   JSL $04D1EF
3C:C62F   8   8   LDA #$1A          ; Load the request in byte mode.
3C:C631   8   8   JSL $0084BC       ; Follow $04:D1EF and return directly.
3C:C635   8   8   RTS
```

### 05:B008

Additional request $22

```asm
; Source    M   X   Instruction       Interpretation
05:B008   8   8   LDA #$22          ; Load the request in byte mode.
05:B00A   8   8   JSL $0084BC       ; After this call the actor changes its own local ID to $61 and clears a global bit.
05:B00E   8   8   LDA #$61
05:B010   8   8   STA $0A
05:B012   8   8   LDA #$80
05:B014   8   8   TRB $1F5F
```

### 08:9662

Additional request $17

```asm
; Source    M   X   Instruction       Interpretation
08:9662   8   8   JSL $04D1EF
08:9666   8   8   LDA #$81
08:9668   8   8   TRB $1F5F
08:966B   8   8   LDA #$17          ; Load the request in byte mode.
08:966D   8   8   JSL $0084BC       ; Long removal tail follows this call without checking A.
08:9671   8   8   JML $02D928
```

### 13:C6D5

Additional request $1A

```asm
; Source    M   X   Instruction       Interpretation
13:C6D5   8   8   JSL $04D1EF
13:C6D9   8   8   LDA #$1A          ; Load the request in byte mode.
13:C6DB   8   8   JSL $0084BC       ; Clear a separate byte in bank $7F before returning.
13:C6DF   8   8   LDA #$00
13:C6E1   8   8   STA $7FCD91
13:C6E5   8   8   RTS
```

### 39:9502

Additional request $19

```asm
; Source    M   X   Instruction       Interpretation
39:9502   8   8   JSL $04D5E5
39:9506   8   8   LDA #$19          ; Load the request in byte mode.
39:9508   8   8   JSL $0084BC       ; Between the $04:D5E5 and $04:D1EF services. The latter precedes clearing +$0B.
39:950C   8   8   JSL $04D1EF
39:9510   8   8   STZ $0B
```

### 3C:A62F

Additional request $1F

```asm
; Source    M   X   Instruction       Interpretation
3C:A62F   8   8   JSL $04D5E5
3C:A633   8   8   LDA #$1F          ; Load the request in byte mode.
3C:A635   8   8   JSL $0084BC       ; Between the $04:D5E5 and $04:D1EF services. The latter precedes clearing +$0B.
3C:A639   8   8   JSL $04D1EF
3C:A63D   8   8   STZ $0B
```

### 3C:B625

Additional request $27

```asm
; Source    M   X   Instruction       Interpretation
3C:B625   8   8   LDA #$27          ; Load the request in byte mode.
3C:B627   8   8   JSL $0084BC       ; This entry immediately widens both register sets and saves DBR on return.
3C:B62B   8   8   REP #$30
3C:B62D  16  16   PHB
```

### 03:AED2

Long replacement after deactivation

```asm
; Source    M   X   Instruction       Interpretation
03:AED2   8   8   DEC $0A54         ; Clear actor status, pass $12 and tail-transfer with no additional return frame.
03:AED5   8   8   JSL $048E49
03:AED9   8   8   STZ $00
03:AEDB   8   8   LDA #$12
03:AEDD   8   8   JML $0084BC
```

### 03:B57F

Tail selection by a separate flag

```asm
; Source    M   X   Instruction       Interpretation
03:B57F   8   8   LDA $1FB2
03:B582   8   8   BIT #$40
03:B584   8   8   BNE $03:B58A      ; Bit 6 of $1FB2 selects $22 instead of $31. The low two bits are still tested in the target.
03:B586   8   8   LDA #$31
03:B588   8   8   BRA $03:B58C
```

### 03:B58A

Converged tail

```asm
; Source    M   X   Instruction       Interpretation
03:B58A   8   8   LDA #$22          ; Load the alternate byte. The previous BRA targets the JML itself.
03:B58C   8   8   JML $0084BC
```

### 08:B95A

Conditional tail

```asm
; Source    M   X   Instruction       Interpretation
08:B95A   8   8   LDA $0CC8
08:B95D   8   8   BNE $08:B976      ; Skip the handoff while the absolute status is nonzero.
08:B95F   8   8   LDA #$04
08:B961   8   8   STA $01
08:B963   8   8   STA $02
08:B965   8   8   REP #$20
08:B967  16   8   LDA $7FCD9A
08:B96B  16   8   STA $1E70
08:B96E  16   8   SEP #$20          ; Narrow A before request $31.
08:B970   8   8   LDA #$31
08:B972   8   8   JML $0084BC
```

### 08:B976

Bypass tail

```asm
; Source    M   X   Instruction       Interpretation
08:B976   8   8   RTL               ; Immediate return on nonzero status.
```

### 00:8316

Example direct access to the inner routine

```asm
; Source    M   X   Instruction       Interpretation
00:8316   8   8   LDA $1FB2
00:8319   8   8   BIT #$01
00:831B   8   8   BNE $00:8322      ; An outer check already skips on bit zero.
00:831D   8   8   LDA #$11
00:831F   8   8   JSR $84CA         ; Bit one can still suppress this request in the core. This near call lacks the long wrapper restoration.
```

### 00:898E

Other near entry

```asm
; Source    M   X   Instruction       Interpretation
00:898E   8   8   LDA #$1C          ; Immediate request to the inner routine. The caller supplies D and receives its register and flag effects directly.
00:8990   8   8   JSR $84CA
```

### 00:9157

Other near entry

```asm
; Source    M   X   Instruction       Interpretation
00:9157   8   8   LDA #$25          ; Immediate request to the inner routine. The caller supplies D and receives its register and flag effects directly.
00:9159   8   8   JSR $84CA
```

### 00:9E0A

Other near entry

```asm
; Source    M   X   Instruction       Interpretation
00:9E0A   8   8   LDA #$1B          ; Immediate request to the inner routine. The caller supplies D and receives its register and flag effects directly.
00:9E0C   8   8   JSR $84CA
```

### 00:9E24

Other near entry

```asm
; Source    M   X   Instruction       Interpretation
00:9E24   8   8   LDA #$21          ; Immediate request to the inner routine. The caller supplies D and receives its register and flag effects directly.
00:9E26   8   8   JSR $84CA
```

### 00:9EFD

Other near entry

```asm
; Source    M   X   Instruction       Interpretation
00:9EFD   8   8   LDA #$31          ; Immediate request to the inner routine. The caller supplies D and receives its register and flag effects directly.
00:9EFF   8   8   JSR $84CA
```

### 00:A0DD

Other near entry

```asm
; Source    M   X   Instruction       Interpretation
00:A0DD   8   8   LDA #$2C          ; Immediate request to the inner routine. The caller supplies D and receives its register and flag effects directly.
00:A0DF   8   8   JSR $84CA
```

## Sources

- `docs/parity/native-code/x3/x3-interrupts.md`
- `docs/parity/native-code/x3/x3-stage-route.md`
- `docs/parity/native-code/x3/x3-actor-hotareeca.md`
- `docs/parity/native-code/x3/x3-boss-victory.md`
- `docs/parity/native-code/x3/x3-service-04d8cf.md`
- `docs/parity/native-code/x3/x3-doppler-route.md`
- `docs/parity/native-code/x3/x3-toxic-seahorse.md`

## Open questions

- Control flow only. No command payload, media data, playback, timing trace or runtime parity was examined. The lookup addresses identify CPU operands only. The actual header and branch for a given selector remain unresolved.
- DBR $06 is supported by startup and the relocated NMI. The wrapper does not establish it. The auxiliary near calls use nominal bank-zero ROM labels. Each JSR retains its actual program bank. The additional direct sites were checked as local instruction paths with byte-width actor or mode context, without proving reachability from reset.
- The producer has no full-buffer guard. The observed reader treats equal offsets as empty. Whether wrap, overlap with other producers or command inhibition occurs on a particular frame needs a runtime trace. No duration is inferred from the handshake loops.

# X3 — Sigma projectile subtypes, splitting and steering

X3 USA projectile $2C is allocated dynamically from eight 64-byte records. Stage 13 index 30 places actor $5E at (1984,2576). Its producer paths request subtypes 0, 2 and 4. After conversion to $5F, the second set requests 6 and 8. Each subtype has a distinct setup and active update. Pattern 1 of subtype 4 makes two independent allocation attempts on the rising collision branch and retires the source even if neither succeeds. Subtype 8 uses a two-update steering divider and a signed 60 countdown, with early alignment accelerating the transition. XSharp should preserve separate initialization, allocation-dependent counters and the actor state mirrors when comparing a future controller.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile at D | +$00 | 1 | Activity byte. Nonzero admits the ordinary pass. The alternate controller test requires bit 7. Subtype zero sets bit 6. | `80:DC61`, `80:DC83`, `04:E3F9`, `02:D935` |
| Projectile at D | +$01 | 1 | Main byte offset. 0 initializes, 2 runs, 4 releases and 6, 8 or 10 handle reactions. | `04:E3B3`, `04:E3D2`, `04:E3FD`, `04:E857`, `04:E9EE` |
| Projectile at D | +$02 | 1 | Even byte offset into a subtype-specific subroutine table. The split copies start at 4, skipping the rise. | `04:E580`, `04:E6AB`, `04:E78E`, `04:E932`, `04:E9F3` |
| Projectile at D | +$05 | 2 | Integer X. Some states only change the low byte. | `80:DCAB`, `04:E431`, `04:E4CE`, `04:E647`, `04:E9FA` |
| Projectile at D | +$08 | 2 | Integer Y. Its low byte indexes the interval test. | `80:DCAF`, `04:E439`, `04:E4D6`, `04:E9B2` |
| Projectile at D | +$0A | 1 | Pool-local projectile ID $2C shared by the two actor producers and split copies. | `80:DCB9`, `05:98A0`, `05:9F3B`, `04:E9D5` |
| Projectile at D | +$0B | 1 | Subtype 0, 2, 4, 6 or 8, already scaled to address pairs of bytes. | `04:E3E8`, `04:E55F`, `05:9868`, `05:988C`, `05:987A`, `05:9F24`, `05:9F06` |
| Projectile at D | +$0E | 1 | Display status tested before refresh for falling shots and after refresh for the redirect subtype. | `80:DCB7`, `04:E779`, `04:E8BD`, `04:E8DF` |
| Projectile at D | +$11 | 1 | Flag byte. Bit 6 chooses horizontal direction and facing. Steering reconstructs the top two bits. | `04:E41E`, `04:E4BC`, `04:E83A`, `04:EA49`, `04:EA4D` |
| Projectile at D | +$12 | 1 | Local attribute selected by owner marker when attached. Rising setup writes four. | `04:E48C`, `04:E666` |
| Projectile at D | +$16 | 1 | Sequence family byte inherited from either producer, also copied on split. | `05:98B4`, `05:9F40`, `04:E9DF` |
| Projectile at D | +$18 | 1 | Byte inherited from the first producer, cleared by the second and inherited on split. | `05:98AF`, `05:9F4C`, `04:E9E4` |
| Projectile at D | +$1A | 2 | Signed 8.8 X velocity. Horizontal flight starts at plus or minus four pixels per update. | `04:E6D4`, `04:E81C`, `04:EA1E` |
| Projectile at D | +$1C | 2 | Signed 8.8 Y velocity. Rising flight starts at -4 and falling starts at +4. | `04:E7B0`, `04:E8A1`, `04:EA24` |
| Projectile at D | +$20 | 2 | Collision descriptor offset. Assumed data bank $06. Updated on slide and fall. | `04:E401`, `04:E405`, `04:E4DD`, `04:E85F`, `04:E8A8` |
| Projectile at D | +$22 | 4 | Previous integer X and Y words saved only on the ordinary dispatcher path. | `80:DCAD`, `80:DCB1` |
| Projectile at D | +$26 | 1 | Subtype-dependent byte initialized alongside health. The attached part refreshes it to eight. | `04:E409`, `04:E503`, `04:E555`, `04:E57A` |
| Projectile at D | +$27 | 1 | Health byte. Initial values in subtype order are 8, 8, 1, 1, 14. | `04:E40B`, `04:E445`, `04:E492`, `04:E507`, `04:E557` |
| Projectile at D | +$28 | 1 | The allocator seeds three. Setup replaces it with $0D for the attached part or two for the other subtypes. | `02:D8FC`, `04:E40F`, `04:E449`, `04:E496`, `04:E4FD`, `04:E54F` |
| Projectile at D | +$2B | 1 | Terrain result. Side mask 3 takes precedence over mask 4 in the rising step. | `04:E6EF`, `04:E7E5`, `04:E7EB`, `04:E906` |
| Projectile at D | +$30 | 1 | Reaction countdown decremented in main state 6 when +$33 is nonnegative. | `04:E3C8`, `04:E4FF`, `04:E551`, `04:E57E` |
| Projectile at D | +$33 | 1 | Negative bypasses the reaction countdown. | `04:E3C4` |
| Projectile at D | +$34 | 2 | Subtype zero uses the low byte as a latched path variant. Horizontal flight stores launch X as a word. | `04:E415`, `04:E5E2`, `04:E6DA`, `04:E728` |
| Projectile at D | +$36 | 1 | Attached path index or steering countdown. The latter starts at 60 and expires on a negative decrement. | `04:E411`, `04:E543`, `04:E617`, `04:E95A`, `04:E976` |
| Projectile at D | +$37 | 1 | Producer index. Selects launch offsets, initial heading or horizontal diversion. | `05:9891`, `05:9F0B`, `05:9F29`, `04:E4C4`, `04:E523`, `04:E71E` |
| Projectile at D | +$38 | 2 | Low-memory backlink to the spawning direct page. Split copies point to the splitting shot. | `05:98C4`, `05:9F5C`, `04:E45B`, `04:E59B`, `04:EA0D` |
| Projectile at D | +$3A | 1 | Current heading for steering, multiplied by four for velocity vectors. | `04:E529`, `04:E96F`, `04:E986`, `04:EA3F` |
| Projectile at D | +$3C | 1 | Launch pattern copied from the owner. Pattern one permits splitting on contact bit 2. | `04:E460`, `04:E498`, `04:E806` |
| Projectile at D | +$3D | 1 | One redirect remaining for subtype 6 or a two-update steering divider for subtype 8. | `04:E4F5`, `04:E547`, `04:E90A`, `04:E963`, `04:E969` |
| Projectile at D | +$3E | 2 | Saved Y used to measure the vertical diversion distance. | `04:E6DE`, `04:E74B`, `04:E756` |
| Linked slot addressed through +$38 | +$0F | 1 | Low six bits select attachment offsets. Bit 6 is required for the scripted path. | `04:E5BD`, `04:E658` |
| Linked slot addressed through +$38 | +$27 | 1 | The linked owner health byte participates in path selection. | `04:E5D9` |
| Linked slot addressed through +$38 | +$3C | 1 | Owner launch pattern sampled once by the rising subtype. | `04:E45D` |
| Low WRAM | $1F54 | 1 | Actor lifecycle mirror. Value 4 requests projectile retirement. | `05:957B`, `05:9BA5`, `04:E56E`, `04:E6A1`, `04:E784`, `04:E8C6`, `04:E922` |
| Low WRAM | $1F55 | 1 | Actor action mirror. Value 6 permits scripted motion. | `05:9580`, `05:9BAA`, `04:E5B6` |
| Low WRAM | $1F58 | 2 | Attached update caches owner X and Y low bytes here. The interval test separately gates on the first byte. | `04:E5A0`, `04:E5AB`, `04:E644`, `04:E64D`, `04:E9AD` |
| Long WRAM | $7FCD91 | 1 | Set on scripted motion entry and cleared on the path terminator. | `04:E5C6`, `04:E61D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:DC66` | `A9 DC` | `80` | `80:DCA9` | `80:DC65` | Capture previous coordinates and dispatch. |
| `80:DC8A` | `B3 DC` | `80` | `80:DCB3` | `80:DC89` | Negative activity calls the controller without updating the position snapshot. |
| `80:DC93` | `36 D6 02` | encoded | `02:D636` | `80:DC92` | Update display bounds. |
| `80:F930` | `15 FA` | `80` | `80:FA15` | `80:DCBD` | Projectile word in bank $80 at $F8D8 + 2 * $2C. No stage placement family applies. |
| `80:FA16` | `B3 E3 04` | encoded | `04:E3B3` | `80:FA15` | Enter with byte registers and the projectile base in D. |
| `04:E3B8` | `E8 E3` | `04` | `04:E3E8` | `04:E3B5` | Initialize. |
| `04:E3BA` | `5F E5` | `04` | `04:E55F` | `04:E3B5` | Run subtype. |
| `04:E3BC` | `A9 E9` | `04` | `04:E9A9` | `04:E3B5` | Release. |
| `04:E3BE` | `C4 E3` | `04` | `04:E3C4` | `04:E3B5` | Conditional reaction. |
| `04:E3C0` | `D0 E3` | `04` | `04:E3D0` | `04:E3B5` | Resume subtype. |
| `04:E3C2` | `D6 E3` | `04` | `04:E3D6` | `04:E3B5` | Resolve reaction. |
| `04:E3CD` | `3F DB 02` | encoded | `02:DB3F` | `04:E3CC` | Delegate on negative flags or countdown expiry. |
| `04:E3D7` | `F6 DD 02` | encoded | `02:DDF6` | `04:E3D6` | Process a shared reaction. |
| `04:E3E5` | `E0 D6 04` | encoded | `04:D6E0` | `04:E3E4` | Request the common impact effect. |
| `04:E3E2` | `5F E5` | `04` | `04:E55F` | `04:E3E1` | Jump to active dispatch in program bank $04. |
| `04:E3ED` | `F7 E3` | `04` | `04:E3F7` | `04:E3EA` | Attached part. |
| `04:E3EF` | `1E E4` | `04` | `04:E41E` | `04:E3EA` | Horizontal launch. |
| `04:E3F1` | `59 E4` | `04` | `04:E459` | `04:E3EA` | Rising launch. |
| `04:E3F3` | `C4 E4` | `04` | `04:E4C4` | `04:E3EA` | Single redirect. |
| `04:E3F5` | `0F E5` | `04` | `04:E50F` | `04:E3EA` | Steering launch. |
| `04:E564` | `6E E5` | `04` | `04:E56E` | `04:E561` | Attached part. |
| `04:E566` | `A1 E6` | `04` | `04:E6A1` | `04:E561` | Horizontal flight. |
| `04:E568` | `82 E7` | `04` | `04:E782` | `04:E561` | Rising flight and split. |
| `04:E56A` | `C6 E8` | `04` | `04:E8C6` | `04:E561` | Single redirect. |
| `04:E56C` | `22 E9` | `04` | `04:E922` | `04:E561` | Steering and final flight. |
| `04:E9AA` | `33 D9 02` | encoded | `02:D933` | `04:E9A9` | Clear slot status through the common release service. |
| `04:E41A` | `67 B9 04` | encoded | `04:B967` | `04:E419` | Select sequence $0F and return. |
| `04:E456` | `67 B9 04` | encoded | `04:B967` | `04:E455` | Select sequence $0A. |
| `04:E4C1` | `67 B9 04` | encoded | `04:B967` | `04:E4C0` | Enter sequence selection. |
| `04:E50C` | `67 B9 04` | encoded | `04:B967` | `04:E50B` | Select sequence $11. |
| `04:E55C` | `67 B9 04` | encoded | `04:B967` | `04:E55B` | Select sequence $12. |
| `04:E586` | `36 D6 02` | encoded | `02:D636` | `04:E585` | Update display bounds. |
| `04:E58A` | `74 CB 04` | encoded | `04:CB74` | `04:E589` | Check common contact status. |
| `04:E58E` | `31 CB 04` | encoded | `04:CB31` | `04:E58D` | Check the second contact status. |
| `04:E592` | `4A B9 04` | encoded | `04:B94A` | `04:E591` | Advance the sequence. |
| `04:E595` | `99 E5` | `04` | `04:E599` | `04:E582` | Follow owner markers. |
| `04:E597` | `F2 E5` | `04` | `04:E5F2` | `04:E582` | Read paired path bytes. |
| `04:E5B4` | `53 E6` | `04` | `04:E653` | `04:E5B3` | Derive attached offsets from owner flags. |
| `04:E5EC` | `67 B9 04` | encoded | `04:B967` | `04:E5EB` | Select $11 plus the variant. |
| `04:E62B` | `67 B9 04` | encoded | `04:B967` | `04:E62A` | Select $0F plus the variant. |
| `04:E62F` | `99 E5` | `04` | `04:E599` | `04:E62E` | Tail jump to the attached update when the path ends. |
| `04:E6B1` | `31 CB 04` | encoded | `04:CB31` | `04:E6B0` | Test contact. |
| `04:E6B5` | `36 D6 02` | encoded | `02:D636` | `04:E6B4` | Refresh display status. |
| `04:E6B9` | `4A B9 04` | encoded | `04:B94A` | `04:E6B8` | Advance the sequence. |
| `04:E6BC` | `C4 E6` | `04` | `04:E6C4` | `04:E6AD` | Prepare. |
| `04:E6BE` | `E7 E6` | `04` | `04:E6E7` | `04:E6AD` | Horizontal motion. |
| `04:E6C0` | `50 E7` | `04` | `04:E750` | `04:E6AD` | Vertical diversion. |
| `04:E6C2` | `75 E7` | `04` | `04:E775` | `04:E6AD` | Fall. |
| `04:E6E8` | `F3 D7 02` | encoded | `02:D7F3` | `04:E6E7` | Move along X. |
| `04:E6EC` | `F7 C0 04` | encoded | `04:C0F7` | `04:E6EB` | Test terrain. |
| `04:E716` | `67 B9 04` | encoded | `04:B967` | `04:E715` | Select falling sequence $0E. |
| `04:E751` | `8E D7 02` | encoded | `02:D78E` | `04:E750` | Integrate both axes. |
| `04:E776` | `12 D8 02` | encoded | `02:D812` | `04:E775` | Advance Y only. |
| `04:E794` | `31 CB 04` | encoded | `04:CB31` | `04:E793` | Test contact. |
| `04:E798` | `36 D6 02` | encoded | `02:D636` | `04:E797` | Refresh display status. |
| `04:E79C` | `4A B9 04` | encoded | `04:B94A` | `04:E79B` | Advance the sequence. |
| `04:E79F` | `AB E7` | `04` | `04:E7AB` | `04:E790` | Launch. |
| `04:E7A1` | `DB E7` | `04` | `04:E7DB` | `04:E790` | Rise. |
| `04:E7A3` | `5A E8` | `04` | `04:E85A` | `04:E790` | Prepare horizontal slide. |
| `04:E7A5` | `77 E8` | `04` | `04:E877` | `04:E790` | Slide. |
| `04:E7A7` | `9C E8` | `04` | `04:E89C` | `04:E790` | Prepare fall. |
| `04:E7A9` | `B7 E8` | `04` | `04:E8B7` | `04:E790` | Fall. |
| `04:E7DE` | `8E D7 02` | encoded | `02:D78E` | `04:E7DD` | Integrate both axes. |
| `04:E7E2` | `F7 C0 04` | encoded | `04:C0F7` | `04:E7E1` | Test terrain. |
| `04:E83D` | `C8 E9` | `04` | `04:E9C8` | `04:E83C` | Attempt a right-moving copy. |
| `04:E853` | `C8 E9` | `04` | `04:E9C8` | `04:E852` | Attempt a left-moving copy even if the first attempt failed. |
| `04:E873` | `67 B9 04` | encoded | `04:B967` | `04:E872` | Select $0D for horizontal movement. |
| `04:E87A` | `F3 D7 02` | encoded | `02:D7F3` | `04:E879` | Integrate X. |
| `04:E87E` | `F7 C0 04` | encoded | `04:C0F7` | `04:E87D` | Test terrain. |
| `04:E8B3` | `67 B9 04` | encoded | `04:B967` | `04:E8B2` | Select $0E. |
| `04:E8BA` | `12 D8 02` | encoded | `02:D812` | `04:E8B9` | Integrate Y. |
| `04:E9CB` | `DE D8 02` | encoded | `02:D8DE` | `04:E9CA` | Request one of eight projectile records. |
| `04:E8CE` | `E0 D6 04` | encoded | `04:D6E0` | `04:E8CD` | Request the common impact effect. |
| `04:E8D9` | `F8 E8` | `04` | `04:E8F8` | `04:E8D8` | Run the motion step directly. |
| `04:E8DC` | `36 D6 02` | encoded | `02:D636` | `04:E8DB` | Refresh display status. |
| `04:E8E4` | `AD E9` | `04` | `04:E9AD` | `04:E8E3` | Check the low-byte interval. |
| `04:E8E9` | `74 CB 04` | encoded | `04:CB74` | `04:E8E8` | Contact with negative result requests impact. |
| `04:E8EF` | `31 CB 04` | encoded | `04:CB31` | `04:E8EE` | A nonzero second result also requests impact. |
| `04:E8F5` | `4A B9 04` | encoded | `04:B94A` | `04:E8F4` | Advance the sequence on continuation. |
| `04:E8FB` | `8E D7 02` | encoded | `02:D78E` | `04:E8FA` | Move both coordinates first. |
| `04:E903` | `F7 C0 04` | encoded | `04:C0F7` | `04:E902` | Test terrain. |
| `04:E90D` | `08 D3 04` | encoded | `04:D308` | `04:E90C` | Aim from this position toward the player. |
| `04:E92A` | `E0 D6 04` | encoded | `04:D6E0` | `04:E929` | Request the impact effect on global state 4 or contact. |
| `04:E938` | `36 D6 02` | encoded | `02:D636` | `04:E937` | Refresh display status without the explicit zero check used by subtype 6. |
| `04:E93C` | `AD E9` | `04` | `04:E9AD` | `04:E93B` | Test the low-byte interval. |
| `04:E941` | `74 CB 04` | encoded | `04:CB74` | `04:E940` | Test contact and branch on negative. |
| `04:E947` | `31 CB 04` | encoded | `04:CB31` | `04:E946` | Test the second result and branch on nonzero. |
| `04:E94D` | `4A B9 04` | encoded | `04:B94A` | `04:E94C` | Advance the sequence. |
| `04:E950` | `54 E9` | `04` | `04:E954` | `04:E934` | Steer. |
| `04:E952` | `8F E9` | `04` | `04:E98F` | `04:E934` | Move twice as fast and test terrain. |
| `04:E957` | `8E D7 02` | encoded | `02:D78E` | `04:E956` | Integrate both axes before changing heading. |
| `04:E96C` | `08 D3 04` | encoded | `04:D308` | `04:E96B` | Compute a target heading from player position. |
| `04:E974` | `13 EA` | `04` | `04:EA13` | `04:E973` | On exact alignment load double velocity. |
| `04:E983` | `1F E1 02` | encoded | `02:E11F` | `04:E982` | Turn one heading step modulo 32. |
| `04:E989` | `29 EA` | `04` | `04:EA29` | `04:E988` | Load ordinary velocity after turning. |
| `04:E98C` | `45 EA` | `04` | `04:EA45` | `04:E98B` | Refresh orientation and sequence. |
| `04:E992` | `13 EA` | `04` | `04:EA13` | `04:E991` | Reload doubled velocity before each terminal move. |
| `04:E995` | `8E D7 02` | encoded | `02:D78E` | `04:E994` | Integrate both axes. |
| `04:E999` | `F7 C0 04` | encoded | `04:C0F7` | `04:E998` | Check terrain. |
| `04:E9A1` | `E0 D6 04` | encoded | `04:D6E0` | `04:E9A0` | On terrain contact request impact and mark for release. The caller still runs its post-step checks. |
| `04:EA16` | `3D EA` | `04` | `04:EA3D` | `04:EA15` | Compute the vector index. |
| `04:EA2C` | `3D EA` | `04` | `04:EA3D` | `04:EA2B` | Use the same index without doubling the values. |
| `04:EA81` | `67 B9 04` | encoded | `04:B967` | `04:EA80` | Select the new sequence. |
| `80:FAEB` | `DD FC` | `80` | `80:FCDD` | `80:DD24` | Actor $5E in the type 3 directory at $FA2F + $BC. |
| `80:FAED` | `E2 FC` | `80` | `80:FCE2` | `80:DD24` | Actor $5F after the in-place transition. |
| `80:FCDE` | `9E 93 05` | encoded | `05:939E` | `80:FCDD` | Enter Sigma at $05:939E. |
| `80:FCE3` | `04 99 05` | encoded | `05:9904` | `80:FCE2` | Enter the converted actor at $05:9904. |
| `05:9589` | `4A B9 04` | encoded | `04:B94A` | `05:9588` | Advance the actor sequence. |
| `05:9BB3` | `4A B9 04` | encoded | `04:B94A` | `05:9BB2` | Advance the actor sequence. |
| `05:94A5` | `5D 98` | `05` | `05:985D` | `05:94A4` | Try subtype zero. |
| `05:95EA` | `7F 98` | `05` | `05:987F` | `05:95E9` | Try subtype 2. |
| `05:96A5` | `6D 98` | `05` | `05:986D` | `05:96A4` | Direct jump within the producer bank. |
| `05:9860` | `DE D8 02` | encoded | `02:D8DE` | `05:985F` | Search for a projectile record. |
| `05:9866` | `99 98` | `05` | `05:9899` | `05:9865` | Initialize common fields on success. |
| `05:9870` | `DE D8 02` | encoded | `02:D8DE` | `05:986F` | Search for a projectile record. |
| `05:9876` | `99 98` | `05` | `05:9899` | `05:9875` | Set common fields only on success. |
| `05:9882` | `DE D8 02` | encoded | `02:D8DE` | `05:9881` | Search for a projectile record. |
| `05:9888` | `99 98` | `05` | `05:9899` | `05:9887` | Initialize common fields. |
| `05:9B5B` | `10 9F` | `05` | `05:9F10` | `05:9B5A` | Invoke the subtype 6 gate. |
| `05:9D14` | `F9 9E` | `05` | `05:9EF9` | `05:9D13` | Try subtype 8. |
| `05:9D19` | `F9 9E` | `05` | `05:9EF9` | `05:9D18` | Try the next index. |
| `05:9D1E` | `F9 9E` | `05` | `05:9EF9` | `05:9D1D` | Make the third attempt. |
| `05:9D23` | `F9 9E` | `05` | `05:9EF9` | `05:9D22` | Make the fourth attempt. |
| `05:9D34` | `F9 9E` | `05` | `05:9EF9` | `05:9D33` | Try one shot. |
| `05:9EFC` | `DE D8 02` | encoded | `02:D8DE` | `05:9EFB` | Search for a projectile record. |
| `05:9F02` | `34 9F` | `05` | `05:9F34` | `05:9F01` | Initialize on success. |
| `05:9F1A` | `DE D8 02` | encoded | `02:D8DE` | `05:9F19` | Search for a projectile record. |
| `05:9F20` | `34 9F` | `05` | `05:9F34` | `05:9F1F` | Set common fields on success. |
| `04:E4DB` | `15 F1` | `06` | `06:F115` | `04:E4DA` | Common redirect descriptor. Bank $06 inferred from shared layout. |
| `04:E53B` | `15 F1` | `06` | `06:F115` | `04:E53A` | Steering descriptor. Bank $06 inferred from shared layout. |
| `04:E70D` | `ED F0` | `06` | `06:F0ED` | `04:E70C` | Falling descriptor. Bank $06 inferred from shared layout. |
| `04:E85D` | `0B F1` | `06` | `06:F10B` | `04:E85C` | Sliding descriptor. Bank $06 inferred from shared layout. |
| `04:E8A6` | `ED F0` | `06` | `06:F0ED` | `04:E8A5` | Falling descriptor after a slide. Bank $06 inferred from shared layout. |
| `04:E475` | `2B F1` | `06` | `06:F12B` | `04:E474` | Six X words indexed by pattern and facing. Bank $06 inferred from shared layout. |
| `04:E47D` | `37 F1` | `06` | `06:F137` | `04:E47C` | Six corresponding Y words. Bank $06 inferred from shared layout. |
| `04:E4C9` | `43 F1` | `06` | `06:F143` | `04:E4C8` | Four X and Y byte pairs with stride two. Bank $06 inferred from shared layout. |
| `04:E514` | `4B F1` | `06` | `06:F14B` | `04:E513` | Four steering spawn displacement pairs. Bank $06 inferred from shared layout. |
| `04:E527` | `53 F1` | `06` | `06:F153` | `04:E526` | Heading bytes 1, 2, 1, 2. Bank $06 inferred from shared layout. |
| `04:E531` | `8E E1` | `06` | `06:E18E` | `04:E530` | Velocity X at stride four. The Y word follows at +2. Bank $06 inferred from shared layout. |
| `04:E5F9` | `9B F1` | `06` | `06:F19B` | `04:E5F8` | Variant zero X stream with 52 entries before zero. Bank $06 inferred from shared layout. |
| `04:E609` | `05 F2` | `06` | `06:F205` | `04:E608` | Variant one X stream with 112 entries before zero. Bank $06 inferred from shared layout. |
| `04:E745` | `1F F1` | `06` | `06:F11F` | `04:E744` | Vertical diversion velocity words indexed by twice the launch pattern. Bank $06 inferred from shared layout. |
| `04:EA7E` | `57 F1` | `06` | `06:F157` | `04:EA7D` | Eight selector bytes indexed by heading bits 1 to 3. Bank $06 inferred from shared layout. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DC59

Process active projectiles.

```asm
; Source    M   X   Instruction       Interpretation
80:DC59   8   8   REP #$20
80:DC5B  16   8   LDA #$1318        ; Start at $1318.
80:DC5E  16   8   TCD
80:DC5F  16   8   SEP #$30          ; Read slot bytes with 8-bit registers.
80:DC61   8   8   LDA $00
80:DC63   8   8   BEQ $80:DC68
80:DC65   8   8   JSR $DCA9         ; Capture previous coordinates and dispatch.
80:DC68   8   8   LDA $1F26
80:DC6B   8   8   BNE $80:DC96      ; Switch loop tails if $1F26 changes.
80:DC6D   8   8   REP #$21
80:DC6F  16   8   TDC
80:DC70  16   8   ADC #$0040        ; Step by 64 bytes.
80:DC73  16   8   CMP #$1518        ; Eight entries below $1518.
80:DC76  16   8   BCC $80:DC5E
80:DC78  16   8   SEP #$30
80:DC7A   8   8   RTS
```

### 80:DC7B

Check the alternate pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DC7B   8   8   REP #$20
80:DC7D  16   8   LDA #$1318
80:DC80  16   8   TCD
80:DC81  16   8   SEP #$30
80:DC83   8   8   LDA $00
80:DC85   8   8   BEQ $80:DC96
80:DC87   8   8   BPL $80:DC8E      ; Nonnegative active entries take the display path only.
80:DC89   8   8   JSR $DCB3         ; Negative activity calls the controller without updating the position snapshot.
80:DC8C   8   8   BRA $80:DC96
```

### 80:DC8E

Check the alternate pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DC8E   8   8   LDA $0E
80:DC90   8   8   BPL $80:DC96      ; Require bit 7 for a display-only call.
80:DC92   8   8   JSL $02D636       ; Update display bounds.
80:DC96   8   8   LDA $1F26
80:DC99   8   8   BEQ $80:DC68      ; Return to the ordinary pass if $1F26 clears.
80:DC9B   8   8   REP #$21
80:DC9D  16   8   TDC
80:DC9E  16   8   ADC #$0040
80:DCA1  16   8   CMP #$1518
80:DCA4  16   8   BCC $80:DC80
80:DCA6  16   8   SEP #$30
80:DCA8   8   8   RTS
```

### 80:DCA9

Capture the previous position and dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22           ; Save integer X.
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24           ; Save integer Y.
80:DCB3  16   8   SEP #$20          ; Alternate entry starts here.
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E           ; Clear display bit 7.
80:DCB9   8   8   LDA $0A
80:DCBB   8   8   ASL A             ; Double the slot selector.
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; Index program-bank words by the doubled byte.
```

### 80:FA15

Call the bank-$04 controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FA15   8   8   JSL $04E3B3       ; Enter with byte registers and the projectile base in D.
80:FA19   8   8   RTS
```

### 04:E3B3

Dispatch by main state.

```asm
; Source    M   X   Instruction       Interpretation
04:E3B3   8   8   LDX $01
04:E3B5   8   8   JMP ($E3B8,X)     ; Six words indexed by even offset, without doubling or a bounds check.
```

### 04:E3C4

Resolve shared reaction states.

```asm
; Source    M   X   Instruction       Interpretation
04:E3C4   8   8   LDA $33
04:E3C6   8   8   BMI $04:E3CC      ; Negative +$33 bypasses the countdown.
04:E3C8   8   8   DEC $30           ; Decrement before testing. Zero initially wraps to $FF.
04:E3CA   8   8   BNE $04:E3E1
04:E3CC   8   8   JML $02DB3F       ; Delegate on negative flags or countdown expiry.
```

### 04:E3D0

Resolve shared reaction states.

```asm
; Source    M   X   Instruction       Interpretation
04:E3D0   8   8   LDA #$02
04:E3D2   8   8   STA $01           ; Restore main state 2.
04:E3D4   8   8   BRA $04:E3E1
```

### 04:E3D6

Resolve shared reaction states.

```asm
; Source    M   X   Instruction       Interpretation
04:E3D6   8   8   JSL $02DDF6       ; Process a shared reaction.
04:E3DA   8   8   LDA $01
04:E3DC   8   8   CMP #$04
04:E3DE   8   8   BEQ $04:E3E4      ; Trigger the extra effect only if the returned state is 4.
04:E3E0   8   8   RTL
```

### 04:E3E1

Resolve shared reaction states.

```asm
; Source    M   X   Instruction       Interpretation
04:E3E1   8   8   JMP $E55F         ; Continue through the active subtype dispatch.
```

### 04:E3E4

Resolve shared reaction states.

```asm
; Source    M   X   Instruction       Interpretation
04:E3E4   8   8   JML $04D6E0       ; Request the common impact effect.
```

### 04:E3E8

Select subtype setup.

```asm
; Source    M   X   Instruction       Interpretation
04:E3E8   8   8   LDX $0B
04:E3EA   8   8   JMP ($E3ED,X)     ; Use +$0B as a raw byte offset, with five observed entries.
```

### 04:E55F

Select subtype update.

```asm
; Source    M   X   Instruction       Interpretation
04:E55F   8   8   LDX $0B
04:E561   8   8   JMP ($E564,X)     ; The five offsets match the initialization table.
```

### 04:E9A9

Release in main state 4.

```asm
; Source    M   X   Instruction       Interpretation
04:E9A9   8   8   JML $02D933       ; Clear slot status through the common release service.
```

### 02:D933

Clear four words during release.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear activity and main state.
02:D937  16   8   STZ $02           ; Clear substate and its neighbor.
02:D939  16   8   STZ $0E           ; Clear display status and flags.
02:D93B  16   8   STZ $2C           ; Clear two more bytes at +$2C.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 02:D8DE

Scan the eight projectile records.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30
02:D8E0  16  16   LDX #$1318
02:D8E3  16  16   LDA $0000,X       ; Test the first word for zero.
02:D8E6  16  16   BEQ $02:D8F8      ; Branch to success with X holding the record address.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Use 64-byte spacing.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518
02:D8F1  16  16   BCC $02:D8E3
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Return nonzero on failure.
02:D8F7   8  16   RTL
```

### 02:D8F8

Return a free record.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Seed +$28 with 3.
02:D8FF   8  16   SEP #$22          ; Set Z and return with A8, X16.
02:D901   8  16   RTL
```

### 04:E3F7

Prepare the attached part.

```asm
; Source    M   X   Instruction       Interpretation
04:E3F7   8   8   LDA #$40
04:E3F9   8   8   TSB $00           ; Set activity bit 6.
04:E3FB   8   8   LDA #$02
04:E3FD   8   8   STA $01
04:E3FF   8   8   LDA #$DF
04:E401   8   8   STA $20
04:E403   8   8   LDA #$F0
04:E405   8   8   STA $21           ; Form $F0DF from bytes.
04:E407   8   8   LDA #$08
04:E409   8   8   STA $26
04:E40B   8   8   STA $27
04:E40D   8   8   LDA #$0D
04:E40F   8   8   STA $28           ; Set +$28 to $0D.
04:E411   8   8   STZ $36           ; Clear the path cursor and both variant bytes.
04:E413   8   8   STZ $3D
04:E415   8   8   STZ $34
04:E417   8   8   LDA #$0F
04:E419   8   8   JSL $04B967       ; Select sequence $0F and return.
04:E41D   8   8   RTL
```

### 04:E41E

Prepare horizontal flight.

```asm
; Source    M   X   Instruction       Interpretation
04:E41E   8   8   LDA $11
04:E420   8   8   BIT #$40
04:E422   8   8   REP #$20          ; Widen A without changing the bit test.
04:E424  16   8   BEQ $04:E42B
04:E426  16   8   LDA #$0024        ; Use +36 when bit 6 is set.
04:E429  16   8   BRA $04:E42E
```

### 04:E42B

Prepare horizontal flight.

```asm
; Source    M   X   Instruction       Interpretation
04:E42B  16   8   LDA #$FFDC        ; Otherwise use -36.
04:E42E  16   8   CLC
04:E42F  16   8   ADC $05
04:E431  16   8   STA $05
04:E433  16   8   LDA #$FFF8        ; Apply -8 vertically.
04:E436  16   8   CLC
04:E437  16   8   ADC $08
04:E439  16   8   STA $08
04:E43B  16   8   SEP #$20
04:E43D   8   8   LDA #$02
04:E43F   8   8   STA $01
04:E441   8   8   LDA #$08
04:E443   8   8   STA $26
04:E445   8   8   STA $27
04:E447   8   8   LDA #$02
04:E449   8   8   STA $28
04:E44B   8   8   LDA #$E3
04:E44D   8   8   STA $20
04:E44F   8   8   LDA #$F0
04:E451   8   8   STA $21           ; Form $F0E3.
04:E453   8   8   LDA #$0A
04:E455   8   8   JML $04B967       ; Select sequence $0A.
```

### 04:E459

Prepare rising flight.

```asm
; Source    M   X   Instruction       Interpretation
04:E459   8   8   REP #$10
04:E45B   8  16   LDX $38
04:E45D   8  16   LDA $003C,X       ; Read the owner pattern through a word pointer.
04:E460   8  16   STA $3C
04:E462   8  16   DEC A             ; Derive 2 * (pattern - 1).
04:E463   8  16   ASL A
04:E464   8  16   SEP #$10
04:E466   8   8   TAY
04:E467   8   8   LDA $11
04:E469   8   8   BIT #$40
04:E46B   8   8   BEQ $04:E472
04:E46D   8   8   TYA
04:E46E   8   8   CLC
04:E46F   8   8   ADC #$06          ; Add six for facing bit 6.
04:E471   8   8   TAY
04:E472   8   8   REP #$20
04:E474  16   8   LDA $F12B,Y       ; Add a signed word from the X table.
04:E477  16   8   CLC
04:E478  16   8   ADC $05
04:E47A  16   8   STA $05
04:E47C  16   8   LDA $F137,Y       ; Add the matching Y word.
04:E47F  16   8   CLC
04:E480  16   8   ADC $08
04:E482  16   8   STA $08
04:E484  16   8   SEP #$20
04:E486   8   8   LDA #$02
04:E488   8   8   STA $01
04:E48A   8   8   LDA #$04
04:E48C   8   8   STA $12
04:E48E   8   8   LDA #$01
04:E490   8   8   STA $26
04:E492   8   8   STA $27
04:E494   8   8   LDA #$02
04:E496   8   8   STA $28
04:E498   8   8   LDA $3C
04:E49A   8   8   CMP #$01
04:E49C   8   8   BNE $04:E4AA      ; Pattern 1 selects $F0F7 and sequence $0B.
04:E49E   8   8   LDA #$F7
04:E4A0   8   8   STA $20
04:E4A2   8   8   LDA #$F0
04:E4A4   8   8   STA $21
04:E4A6   8   8   LDA #$0B
04:E4A8   8   8   BRA $04:E4C0
```

### 04:E4AA

Prepare rising flight.

```asm
; Source    M   X   Instruction       Interpretation
04:E4AA   8   8   LDA #$01          ; Others select $F101 and sequence $0C.
04:E4AC   8   8   STA $20
04:E4AE   8   8   LDA #$F1
04:E4B0   8   8   STA $21
04:E4B2   8   8   LDA $3C
04:E4B4   8   8   CMP #$03
04:E4B6   8   8   BNE $04:E4BE
04:E4B8   8   8   LDA $11
04:E4BA   8   8   EOR #$40          ; Flip bit 6 for pattern 3.
04:E4BC   8   8   STA $11
04:E4BE   8   8   LDA #$0C
04:E4C0   8   8   JML $04B967       ; Enter sequence selection.
```

### 04:E4C4

Prepare a projectile that redirects once.

```asm
; Source    M   X   Instruction       Interpretation
04:E4C4   8   8   LDA $37
04:E4C6   8   8   ASL A             ; Index byte pairs by twice the producer index.
04:E4C7   8   8   TAX
04:E4C8   8   8   LDA $F143,X
04:E4CB   8   8   CLC
04:E4CC   8   8   ADC $05
04:E4CE   8   8   STA $05           ; Add X to the low byte only.
04:E4D0   8   8   LDA $F144,X
04:E4D3   8   8   CLC
04:E4D4   8   8   ADC $08
04:E4D6   8   8   STA $08           ; Add Y without page carry.
04:E4D8   8   8   REP #$20
04:E4DA  16   8   LDA #$F115
04:E4DD  16   8   STA $20           ; Assign $F115.
04:E4DF  16   8   STZ $1A
04:E4E1  16   8   STZ $1C
04:E4E3  16   8   SEP #$20
04:E4E5   8   8   LDA $37
04:E4E7   8   8   AND #$02
04:E4E9   8   8   BEQ $04:E4EF
04:E4EB   8   8   LDA #$02
04:E4ED   8   8   BRA $04:E4F1
```

### 04:E4EF

Prepare a projectile that redirects once.

```asm
; Source    M   X   Instruction       Interpretation
04:E4EF   8   8   LDA #$FE
04:E4F1   8   8   STA $1B           ; Set the high X velocity byte to +2 for bit 1 set or -2 otherwise.
04:E4F3   8   8   LDA #$01
04:E4F5   8   8   STA $3D           ; Allow one redirect.
04:E4F7   8   8   LDA #$02
04:E4F9   8   8   STA $01
04:E4FB   8   8   LDA #$02
04:E4FD   8   8   STA $28
04:E4FF   8   8   STZ $30
04:E501   8   8   LDA #$08
04:E503   8   8   STA $26
04:E505   8   8   LDA #$01
04:E507   8   8   STA $27
04:E509   8   8   LDA #$11
04:E50B   8   8   JML $04B967       ; Select sequence $11.
```

### 04:E50F

Prepare a steering projectile.

```asm
; Source    M   X   Instruction       Interpretation
04:E50F   8   8   LDA $37
04:E511   8   8   ASL A
04:E512   8   8   TAX
04:E513   8   8   LDA $F14B,X       ; Read a different low-byte displacement pair.
04:E516   8   8   CLC
04:E517   8   8   ADC $05
04:E519   8   8   STA $05
04:E51B   8   8   LDA $F14C,X
04:E51E   8   8   CLC
04:E51F   8   8   ADC $08
04:E521   8   8   STA $08
04:E523   8   8   LDA $37
04:E525   8   8   TAX
04:E526   8   8   LDA $F153,X       ; Use the unscaled producer index to select a heading.
04:E529   8   8   STA $3A
04:E52B   8   8   ASL A             ; Multiply heading by four.
04:E52C   8   8   ASL A
04:E52D   8   8   TAX
04:E52E   8   8   REP #$20
04:E530  16   8   LDA $E18E,X       ; Read two consecutive velocity words.
04:E533  16   8   STA $1A
04:E535  16   8   LDA $E190,X
04:E538  16   8   STA $1C
04:E53A  16   8   LDA #$F115
04:E53D  16   8   STA $20           ; Assign $F115.
04:E53F  16   8   SEP #$20
04:E541   8   8   LDA #$3C
04:E543   8   8   STA $36           ; Initialize the signed countdown to 60.
04:E545   8   8   LDA #$02
04:E547   8   8   STA $3D
04:E549   8   8   LDA #$02          ; Enter active state.
04:E54B   8   8   STA $01
04:E54D   8   8   LDA #$02
04:E54F   8   8   STA $28
04:E551   8   8   STZ $30
04:E553   8   8   LDA #$0E
04:E555   8   8   STA $26
04:E557   8   8   STA $27
04:E559   8   8   LDA #$12
04:E55B   8   8   JML $04B967       ; Select sequence $12.
```

### 04:E56E

Run the attached part.

```asm
; Source    M   X   Instruction       Interpretation
04:E56E   8   8   LDA $1F54
04:E571   8   8   CMP #$04
04:E573   8   8   BNE $04:E578
04:E575   8   8   STA $01           ; Store the retirement state on the owner end signal.
04:E577   8   8   RTL
```

### 04:E578

Run the attached part.

```asm
; Source    M   X   Instruction       Interpretation
04:E578   8   8   LDA #$08          ; Refresh both bytes to eight and clear the reaction timer.
04:E57A   8   8   STA $26
04:E57C   8   8   STA $27
04:E57E   8   8   STZ $30
04:E580   8   8   LDX $02
04:E582   8   8   JSR ($E595,X)     ; Choose linked or scripted movement.
04:E585   8   8   JSL $02D636       ; Update display bounds.
04:E589   8   8   JSL $04CB74       ; Check common contact status.
04:E58D   8   8   JSL $04CB31       ; Check the second contact status.
04:E591   8   8   JML $04B94A       ; Advance the sequence.
```

### 04:E599

Follow the owner or begin the scripted path.

```asm
; Source    M   X   Instruction       Interpretation
04:E599   8   8   REP #$10
04:E59B   8  16   LDX $38           ; Load the owner pointer.
04:E59D   8  16   LDA $0005,X
04:E5A0   8  16   STA $1F58         ; Save the two owner low coordinate bytes in shared RAM, copying high bytes locally.
04:E5A3   8  16   LDA $0006,X
04:E5A6   8  16   STA $06
04:E5A8   8  16   LDA $0008,X
04:E5AB   8  16   STA $1F59
04:E5AE   8  16   LDA $0009,X
04:E5B1   8  16   STA $09
04:E5B3   8  16   JSR $E653         ; Derive attached offsets from owner flags.
04:E5B6   8  16   LDA $1F55
04:E5B9   8  16   CMP #$06          ; Require action 6.
04:E5BB   8  16   BNE $04:E5EF
04:E5BD   8  16   LDA $000F,X
04:E5C0   8  16   BIT #$40          ; Also require owner flag $40.
04:E5C2   8  16   BEQ $04:E5EF
04:E5C4   8  16   LDA #$01
04:E5C6   8  16   STA $7FCD91       ; Mark the scripted path active.
04:E5CA   8  16   LDA $0011,X
04:E5CD   8  16   ORA #$2B
04:E5CF   8  16   STA $11
04:E5D1   8  16   LDA #$02
04:E5D3   8  16   STA $02           ; Change to path substate 2.
04:E5D5   8  16   LDA $34
04:E5D7   8  16   BNE $04:E5E4      ; Keep any existing variant latch.
04:E5D9   8  16   LDA $0027,X
04:E5DC   8  16   CMP #$08          ; Latch variant one if the byte subtraction by eight is negative.
04:E5DE   8  16   BPL $04:E5E4
04:E5E0   8  16   LDA #$01
04:E5E2   8  16   STA $34
04:E5E4   8  16   REP #$10
04:E5E6   8  16   LDA $34
04:E5E8   8  16   CLC
04:E5E9   8  16   ADC #$11
04:E5EB   8  16   JSL $04B967       ; Select $11 plus the variant.
04:E5EF   8  16   SEP #$10          ; Return with byte indexes.
04:E5F1   8   8   RTS
```

### 04:E5F2

Advance or end the scripted path.

```asm
; Source    M   X   Instruction       Interpretation
04:E5F2   8   8   LDX $36
04:E5F4   8   8   LDA $34
04:E5F6   8   8   BNE $04:E608
04:E5F8   8   8   LDA $F19B,X       ; Variant zero reads X at $F19B and Y at $F1D0.
04:E5FB   8   8   BEQ $04:E61B
04:E5FD   8   8   STA $0002
04:E600   8   8   LDA $F1D0,X
04:E603   8   8   STA $0004
04:E606   8   8   BRA $04:E616
```

### 04:E608

Advance or end the scripted path.

```asm
; Source    M   X   Instruction       Interpretation
04:E608   8   8   LDA $F205,X       ; Variant one uses $F205 and $F276.
04:E60B   8   8   BEQ $04:E61B
04:E60D   8   8   STA $0002
04:E610   8   8   LDA $F276,X
04:E613   8   8   STA $0004
04:E616   8   8   INX
04:E617   8   8   STX $36           ; Advance the cursor only for a nonzero X entry.
04:E619   8   8   BRA $04:E631
```

### 04:E61B

Advance or end the scripted path.

```asm
; Source    M   X   Instruction       Interpretation
04:E61B   8   8   LDA #$00
04:E61D   8   8   STA $7FCD91       ; Clear path-active memory on the X terminator.
04:E621   8   8   STZ $02
04:E623   8   8   STZ $36
04:E625   8   8   LDA $34
04:E627   8   8   CLC
04:E628   8   8   ADC #$0F
04:E62A   8   8   JSL $04B967       ; Select $0F plus the variant.
04:E62E   8   8   JMP $E599         ; Re-enter owner tracking on this update.
```

### 04:E631

Advance or end the scripted path.

```asm
; Source    M   X   Instruction       Interpretation
04:E631   8   8   LDA $11
04:E633   8   8   BIT #$40
04:E635   8   8   BEQ $04:E640
04:E637   8   8   LDA $0002
04:E63A   8   8   EOR #$FF          ; Negate horizontal displacement when bit 6 is set.
04:E63C   8   8   INC A
04:E63D   8   8   STA $0002
04:E640   8   8   LDA $0002
04:E643   8   8   CLC
04:E644   8   8   ADC $1F58
04:E647   8   8   STA $05           ; Add offsets to the saved bytes without propagating page carry.
04:E649   8   8   LDA $0004
04:E64C   8   8   CLC
04:E64D   8   8   ADC $1F59
04:E650   8   8   STA $08
04:E652   8   8   RTS
```

### 04:E653

Derive attached offsets.

```asm
; Source    M   X   Instruction       Interpretation
04:E653   8  16   REP #$10
04:E655   8  16   STZ $0001
04:E658   8  16   LDA $000F,X
04:E65B   8  16   AND #$3F          ; Mask the owner marker to six bits.
04:E65D   8  16   STA $0000
04:E660   8  16   LDY $0000
04:E663   8  16   LDA $F187,Y       ; Select the per-marker attribute.
04:E666   8  16   STA $12
04:E668   8  16   ASL $0000         ; Double the index for displacement pairs.
04:E66B   8  16   LDY $0000
04:E66E   8  16   LDA $F15F,Y
04:E671   8  16   STA $0002
04:E674   8  16   LDA $F160,Y
04:E677   8  16   STA $0004
04:E67A   8  16   LDA $0011,X
04:E67D   8  16   INC A
04:E67E   8  16   INC A
04:E67F   8  16   STA $11           ; Copy owner flags plus two.
04:E681   8  16   BIT #$40
04:E683   8  16   BEQ $04:E68E
04:E685   8  16   LDA $0002
04:E688   8  16   EOR #$FF          ; Conditionally negate the X displacement.
04:E68A   8  16   INC A
04:E68B   8  16   STA $0002
04:E68E   8  16   LDA $0002
04:E691   8  16   CLC
04:E692   8  16   ADC $0005,X
04:E695   8  16   STA $05           ; Write position low bytes.
04:E697   8  16   LDA $0004
04:E69A   8  16   CLC
04:E69B   8  16   ADC $0008,X
04:E69E   8  16   STA $08
04:E6A0   8  16   RTS
```

### 04:E6A1

Run horizontal flight.

```asm
; Source    M   X   Instruction       Interpretation
04:E6A1   8   8   LDA $1F54
04:E6A4   8   8   CMP #$04
04:E6A6   8   8   BNE $04:E6AB
04:E6A8   8   8   STA $01           ; Retire on global state 4.
04:E6AA   8   8   RTL
```

### 04:E6AB

Run horizontal flight.

```asm
; Source    M   X   Instruction       Interpretation
04:E6AB   8   8   LDX $02
04:E6AD   8   8   JSR ($E6BC,X)     ; Index four subroutines by +$02.
04:E6B0   8   8   JSL $04CB31       ; Test contact.
04:E6B4   8   8   JSL $02D636       ; Refresh display status.
04:E6B8   8   8   JML $04B94A       ; Advance the sequence.
```

### 04:E6C4

Move horizontally with an optional vertical diversion.

```asm
; Source    M   X   Instruction       Interpretation
04:E6C4   8   8   LDA $11           ; Move horizontally with an optional vertical diversion.
04:E6C6   8   8   BIT #$40
04:E6C8   8   8   REP #$20
04:E6CA  16   8   BEQ $04:E6D1
04:E6CC  16   8   LDA #$0400
04:E6CF  16   8   BRA $04:E6D4
```

### 04:E6D1

Move horizontally with an optional vertical diversion.

```asm
; Source    M   X   Instruction       Interpretation
04:E6D1  16   8   LDA #$FC00
04:E6D4  16   8   STA $1A           ; Store horizontal velocity +4 or -4 in 8.8 units.
04:E6D6  16   8   STZ $1C
04:E6D8  16   8   LDA $05
04:E6DA  16   8   STA $34           ; Save both launch coordinates.
04:E6DC  16   8   LDA $08
04:E6DE  16   8   STA $3E
04:E6E0  16   8   SEP #$20
04:E6E2   8   8   LDA #$02
04:E6E4   8   8   STA $02
04:E6E6   8   8   RTS
```

### 04:E6E7

Move horizontally with an optional vertical diversion.

```asm
; Source    M   X   Instruction       Interpretation
04:E6E7   8   8   JSL $02D7F3       ; Move along X.
04:E6EB   8   8   JSL $04C0F7       ; Test terrain.
04:E6EF   8   8   LDA $2B
04:E6F1   8   8   BIT #$03
04:E6F3   8   8   BEQ $04:E71E      ; Only the low two contact bits start the falling route.
04:E6F5   8   8   BIT #$02
04:E6F7   8   8   BNE $04:E700
04:E6F9   8   8   LDA $F2E8
04:E6FC   8   8   STA $05
04:E6FE   8   8   BRA $04:E705
```

### 04:E700

Move horizontally with an optional vertical diversion.

```asm
; Source    M   X   Instruction       Interpretation
04:E700   8   8   LDA $F2E7
04:E703   8   8   STA $05
04:E705   8   8   REP #$20          ; Set downward velocity and descriptor $F0ED.
04:E707  16   8   LDA #$0400
04:E70A  16   8   STA $1C
04:E70C  16   8   LDA #$F0ED
04:E70F  16   8   STA $20
04:E711  16   8   SEP #$20
04:E713   8   8   LDA #$0E
04:E715   8   8   JSL $04B967       ; Select falling sequence $0E.
04:E719   8   8   LDA #$06
04:E71B   8   8   STA $02
04:E71D   8   8   RTS
```

### 04:E71E

Move horizontally with an optional vertical diversion.

```asm
; Source    M   X   Instruction       Interpretation
04:E71E   8   8   LDA $37
04:E720   8   8   BEQ $04:E74F      ; Patterns zero and three stay horizontal.
04:E722   8   8   CMP #$03
04:E724   8   8   BEQ $04:E74F
04:E726   8   8   REP #$20
04:E728  16   8   LDA $34
04:E72A  16   8   SEC
04:E72B  16   8   SBC $05
04:E72D  16   8   BPL $04:E733
04:E72F  16   8   EOR #$FFFF
04:E732  16   8   INC A
04:E733  16   8   CMP #$0010
04:E736  16   8   SEP #$20
04:E738   8   8   BMI $04:E74F      ; Defer until the absolute X difference reaches 16 in the normal signed range.
04:E73A   8   8   LDA #$04
04:E73C   8   8   STA $02
04:E73E   8   8   LDA $37
04:E740   8   8   ASL A
04:E741   8   8   TAX
04:E742   8   8   REP #$20
04:E744  16   8   LDA $F11F,X       ; Index a Y velocity word by twice the pattern.
04:E747  16   8   STA $1C
04:E749  16   8   LDA $08
04:E74B  16   8   STA $3E
04:E74D  16   8   SEP #$20
04:E74F   8   8   RTS
```

### 04:E750

Move horizontally with an optional vertical diversion.

```asm
; Source    M   X   Instruction       Interpretation
04:E750   8   8   JSL $02D78E       ; Integrate both axes.
04:E754   8   8   REP #$20
04:E756  16   8   LDA $3E
04:E758  16   8   SEC
04:E759  16   8   SBC $08
04:E75B  16   8   BPL $04:E761
04:E75D  16   8   EOR #$FFFF
04:E760  16   8   INC A
04:E761  16   8   CMP #$0018
04:E764  16   8   SEP #$20
04:E766   8   8   BMI $04:E774      ; Continue until the absolute Y difference reaches 24.
04:E768   8   8   STZ $37           ; Clear the pattern to prevent another diversion.
04:E76A   8   8   LDA #$02
04:E76C   8   8   STA $02
04:E76E   8   8   REP #$20
04:E770  16   8   STZ $1C
04:E772  16   8   SEP #$20
04:E774   8   8   RTS
```

### 04:E775

Move horizontally with an optional vertical diversion.

```asm
; Source    M   X   Instruction       Interpretation
04:E775   8   8   JSL $02D812       ; Advance Y only.
04:E779   8   8   LDA $0E           ; Test display status before the shared refresh.
04:E77B   8   8   BNE $04:E781
04:E77D   8   8   LDA #$04
04:E77F   8   8   STA $01
04:E781   8   8   RTS
```

### 04:E782

Run rising flight.

```asm
; Source    M   X   Instruction       Interpretation
04:E782   8   8   SEP #$20
04:E784   8   8   LDA $1F54
04:E787   8   8   CMP #$04
04:E789   8   8   BNE $04:E78E
04:E78B   8   8   STA $01           ; Retire on global state 4.
04:E78D   8   8   RTL
```

### 04:E78E

Run rising flight.

```asm
; Source    M   X   Instruction       Interpretation
04:E78E   8   8   LDX $02
04:E790   8   8   JSR ($E79F,X)     ; Index six subroutines.
04:E793   8   8   JSL $04CB31       ; Test contact.
04:E797   8   8   JSL $02D636       ; Refresh display status.
04:E79B   8   8   JML $04B94A       ; Advance the sequence.
```

### 04:E7AB

Rise and handle the first collision.

```asm
; Source    M   X   Instruction       Interpretation
04:E7AB   8   8   REP #$20
04:E7AD  16   8   LDA #$FC00
04:E7B0  16   8   STA $1C           ; Set Y velocity to -4.
04:E7B2  16   8   STZ $1A
04:E7B4  16   8   SEP #$20
04:E7B6   8   8   LDA $3C
04:E7B8   8   8   CMP #$01
04:E7BA   8   8   BEQ $04:E7D6      ; Pattern 1 rises vertically. Others also move by four horizontally.
04:E7BC   8   8   LDA $11
04:E7BE   8   8   BIT #$40
04:E7C0   8   8   BNE $04:E7CD
04:E7C2   8   8   REP #$20
04:E7C4  16   8   LDA #$FC00
04:E7C7  16   8   STA $1A
04:E7C9  16   8   SEP #$20
04:E7CB   8   8   BRA $04:E7D6
```

### 04:E7CD

Rise and handle the first collision.

```asm
; Source    M   X   Instruction       Interpretation
04:E7CD   8   8   REP #$20          ; Rise and handle the first collision.
04:E7CF  16   8   LDA #$0400
04:E7D2  16   8   STA $1A
04:E7D4  16   8   SEP #$20
04:E7D6   8   8   LDA #$02
04:E7D8   8   8   STA $02
04:E7DA   8   8   RTS
```

### 04:E7DB

Rise and handle the first collision.

```asm
; Source    M   X   Instruction       Interpretation
04:E7DB   8   8   SEP #$20
04:E7DD   8   8   JSL $02D78E       ; Integrate both axes.
04:E7E1   8   8   JSL $04C0F7       ; Test terrain.
04:E7E5   8   8   LDA $2B
04:E7E7   8   8   BIT #$03
04:E7E9   8   8   BNE $04:E7F1      ; Side bits take precedence over bit 2.
04:E7EB   8   8   BIT #$04
04:E7ED   8   8   BNE $04:E806
04:E7EF   8   8   BRA $04:E859
```

### 04:E7F1

Rise and handle the first collision.

```asm
; Source    M   X   Instruction       Interpretation
04:E7F1   8   8   BIT #$02          ; Rise and handle the first collision.
04:E7F3   8   8   BNE $04:E7FC
04:E7F5   8   8   LDA $F2E8
04:E7F8   8   8   STA $05
04:E7FA   8   8   BRA $04:E801
```

### 04:E7FC

Rise and handle the first collision.

```asm
; Source    M   X   Instruction       Interpretation
04:E7FC   8   8   LDA $F2E7
04:E7FF   8   8   STA $05
04:E801   8   8   LDA #$08          ; Side contact selects substate 8.
04:E803   8   8   STA $02
04:E805   8   8   RTS
```

### 04:E806

Rise and handle the first collision.

```asm
; Source    M   X   Instruction       Interpretation
04:E806   8   8   LDA $3C
04:E808   8   8   CMP #$01
04:E80A   8   8   BEQ $04:E827      ; Pattern 1 takes the split branch when bit 2 is set.
04:E80C   8   8   LDA $11
04:E80E   8   8   BIT #$40
04:E810   8   8   REP #$20
04:E812  16   8   BEQ $04:E819
04:E814  16   8   LDA #$0400
04:E817  16   8   BRA $04:E81C
```

### 04:E819

Rise and handle the first collision.

```asm
; Source    M   X   Instruction       Interpretation
04:E819  16   8   LDA #$FC00
04:E81C  16   8   STA $1A           ; Other patterns prepare horizontal velocity and stop rising.
04:E81E  16   8   STZ $1C
04:E820  16   8   SEP #$20
04:E822   8   8   LDA #$04
04:E824   8   8   STA $02
04:E826   8   8   RTS
```

### 04:E827

Rise and handle the first collision.

```asm
; Source    M   X   Instruction       Interpretation
04:E827   8   8   REP #$20
04:E829  16   8   LDA #$0400
04:E82C  16   8   STA $1A
04:E82E  16   8   STZ $1C
04:E830  16   8   SEP #$20
04:E832   8   8   LDA $11
04:E834   8   8   BIT #$40
04:E836   8   8   BNE $04:E83C
04:E838   8   8   LDA #$40
04:E83A   8   8   TSB $11
04:E83C   8   8   JSR $E9C8         ; Attempt a right-moving copy.
04:E83F   8   8   REP #$20
04:E841  16   8   LDA #$FC00
04:E844  16   8   STA $1A
04:E846  16   8   SEP #$20
04:E848   8   8   LDA $11
04:E84A   8   8   BIT #$40
04:E84C   8   8   BEQ $04:E852
04:E84E   8   8   LDA #$40
04:E850   8   8   TRB $11
04:E852   8   8   JSR $E9C8         ; Attempt a left-moving copy even if the first attempt failed.
04:E855   8   8   LDA #$04
04:E857   8   8   STA $01           ; Mark the original for release regardless of allocation success.
04:E859   8   8   RTS
```

### 04:E85A

Slide and then fall.

```asm
; Source    M   X   Instruction       Interpretation
04:E85A   8   8   REP #$20
04:E85C  16   8   LDA #$F10B
04:E85F  16   8   STA $20           ; Assign $F10B.
04:E861  16   8   SEP #$20
04:E863   8   8   LDA $F2E9
04:E866   8   8   STA $08           ; Clamp the Y low byte.
04:E868   8   8   LDA #$02
04:E86A   8   8   STA $28
04:E86C   8   8   LDA #$06
04:E86E   8   8   STA $02
04:E870   8   8   LDA #$0D
04:E872   8   8   JSL $04B967       ; Select $0D for horizontal movement.
04:E876   8   8   RTS
```

### 04:E877

Slide and then fall.

```asm
; Source    M   X   Instruction       Interpretation
04:E877   8   8   SEP #$20
04:E879   8   8   JSL $02D7F3       ; Integrate X.
04:E87D   8   8   JSL $04C0F7       ; Test terrain.
04:E881   8   8   LDA $2B
04:E883   8   8   BIT #$03
04:E885   8   8   BEQ $04:E89B      ; Continue sliding with no side contact.
04:E887   8   8   BIT #$02
04:E889   8   8   BNE $04:E892
04:E88B   8   8   LDA $F2E8
04:E88E   8   8   STA $05
04:E890   8   8   BRA $04:E897
```

### 04:E892

Slide and then fall.

```asm
; Source    M   X   Instruction       Interpretation
04:E892   8   8   LDA $F2E7
04:E895   8   8   STA $05
04:E897   8   8   LDA #$08
04:E899   8   8   STA $02           ; Advance to fall setup.
04:E89B   8   8   RTS
```

### 04:E89C

Slide and then fall.

```asm
; Source    M   X   Instruction       Interpretation
04:E89C   8   8   REP #$20
04:E89E  16   8   LDA #$0400
04:E8A1  16   8   STA $1C           ; Set Y velocity to +4 and zero X velocity.
04:E8A3  16   8   STZ $1A
04:E8A5  16   8   LDA #$F0ED
04:E8A8  16   8   STA $20
04:E8AA  16   8   SEP #$20
04:E8AC   8   8   LDA #$0A
04:E8AE   8   8   STA $02
04:E8B0   8   8   LDA #$0E
04:E8B2   8   8   JSL $04B967       ; Select $0E.
04:E8B6   8   8   RTS
```

### 04:E8B7

Slide and then fall.

```asm
; Source    M   X   Instruction       Interpretation
04:E8B7   8   8   SEP #$20
04:E8B9   8   8   JSL $02D812       ; Integrate Y.
04:E8BD   8   8   LDA $0E           ; Sample the prior display result before the caller refreshes it.
04:E8BF   8   8   BNE $04:E8C5
04:E8C1   8   8   LDA #$04
04:E8C3   8   8   STA $01
04:E8C5   8   8   RTS
```

### 04:E9C8

Try to duplicate the rising projectile.

```asm
; Source    M   X   Instruction       Interpretation
04:E9C8   8   8   REP #$10
04:E9CA   8  16   JSL $02D8DE       ; Request one of eight projectile records.
04:E9CE   8  16   BNE $04:EA10      ; On failure skip the whole copy and restore widths.
04:E9D0   8  16   INC $0000,X
04:E9D3   8  16   LDA #$2C
04:E9D5   8  16   STA $000A,X       ; Keep the same projectile ID.
04:E9D8   8  16   LDA $11
04:E9DA   8  16   STA $0011,X
04:E9DD   8  16   LDA $16
04:E9DF   8  16   STA $0016,X
04:E9E2   8  16   LDA $18
04:E9E4   8  16   STA $0018,X
04:E9E7   8  16   LDA $0B
04:E9E9   8  16   STA $000B,X       ; Inherit subtype.
04:E9EC   8  16   LDA #$02
04:E9EE   8  16   STA $0001,X       ; Bypass initialization.
04:E9F1   8  16   LDA #$04
04:E9F3   8  16   STA $0002,X       ; Begin at horizontal slide preparation.
04:E9F6   8  16   REP #$20
04:E9F8  16  16   LDA $05
04:E9FA  16  16   STA $0005,X       ; Copy position and both velocity words.
04:E9FD  16  16   LDA $08
04:E9FF  16  16   STA $0008,X
04:EA02  16  16   LDA $1A
04:EA04  16  16   STA $001A,X
04:EA07  16  16   LDA $1C
04:EA09  16  16   STA $001C,X
04:EA0C  16  16   TDC
04:EA0D  16  16   STA $0038,X       ; The backlink points at the splitting projectile itself.
04:EA10  16  16   SEP #$30          ; Restore byte widths on both outcomes.
04:EA12   8   8   RTS
```

### 04:E8C6

Integrate and redirect once.

```asm
; Source    M   X   Instruction       Interpretation
04:E8C6   8   8   LDA $1F54
04:E8C9   8   8   CMP #$04
04:E8CB   8   8   BNE $04:E8D6
04:E8CD   8   8   JSL $04D6E0       ; Request the common impact effect.
04:E8D1   8   8   LDA #$04
04:E8D3   8   8   STA $01           ; Mark for release.
04:E8D5   8   8   RTL
```

### 04:E8D6

Integrate and redirect once.

```asm
; Source    M   X   Instruction       Interpretation
04:E8D6   8   8   LDX $02
04:E8D8   8   8   JSR $E8F8         ; Run the motion step directly.
04:E8DB   8   8   JSL $02D636       ; Refresh display status.
04:E8DF   8   8   LDA $0E
04:E8E1   8   8   BEQ $04:E8D1      ; Zero display bypasses impact.
04:E8E3   8   8   JSR $E9AD         ; Check the low-byte interval.
04:E8E6   8   8   BCS $04:E8CD
04:E8E8   8   8   JSL $04CB74       ; Contact with negative result requests impact.
04:E8EC   8   8   BMI $04:E8CD
04:E8EE   8   8   JSL $04CB31       ; A nonzero second result also requests impact.
04:E8F2   8   8   BNE $04:E8CD
04:E8F4   8   8   JML $04B94A       ; Advance the sequence on continuation.
```

### 04:E8F8

Integrate and redirect once.

```asm
; Source    M   X   Instruction       Interpretation
04:E8F8   8   8   SEP #$20
04:E8FA   8   8   JSL $02D78E       ; Move both coordinates first.
04:E8FE   8   8   LDA $3D
04:E900   8   8   BEQ $04:E921      ; A depleted redirect count skips terrain.
04:E902   8   8   JSL $04C0F7       ; Test terrain.
04:E906   8   8   LDA $2B
04:E908   8   8   BEQ $04:E921
04:E90A   8   8   DEC $3D           ; Decrement on any nonzero contact.
04:E90C   8   8   JSL $04D308       ; Aim from this position toward the player.
04:E910   8   8   ASL A
04:E911   8   8   ASL A
04:E912   8   8   TAX
04:E913   8   8   REP #$20
04:E915  16   8   LDA $E18E,X       ; Load the new velocity pair for later movement.
04:E918  16   8   STA $1A
04:E91A  16   8   LDA $E190,X
04:E91D  16   8   STA $1C
04:E91F  16   8   SEP #$20
04:E921   8   8   RTS
```

### 04:E922

Run steering or terminal flight.

```asm
; Source    M   X   Instruction       Interpretation
04:E922   8   8   LDA $1F54
04:E925   8   8   CMP #$04
04:E927   8   8   BNE $04:E932
04:E929   8   8   JSL $04D6E0       ; Request the impact effect on global state 4 or contact.
04:E92D   8   8   LDA #$04
04:E92F   8   8   STA $01
04:E931   8   8   RTL
```

### 04:E932

Run steering or terminal flight.

```asm
; Source    M   X   Instruction       Interpretation
04:E932   8   8   LDX $02
04:E934   8   8   JSR ($E950,X)     ; Select one of two steps.
04:E937   8   8   JSL $02D636       ; Refresh display status without the explicit zero check used by subtype 6.
04:E93B   8   8   JSR $E9AD         ; Test the low-byte interval.
04:E93E   8   8   BCS $04:E8CD      ; Carry takes the other subtype impact branch.
04:E940   8   8   JSL $04CB74       ; Test contact and branch on negative.
04:E944   8   8   BMI $04:E929
04:E946   8   8   JSL $04CB31       ; Test the second result and branch on nonzero.
04:E94A   8   8   BNE $04:E929
04:E94C   8   8   JML $04B94A       ; Advance the sequence.
```

### 04:E954

Update steering and terminal motion.

```asm
; Source    M   X   Instruction       Interpretation
04:E954   8   8   SEP #$20
04:E956   8   8   JSL $02D78E       ; Integrate both axes before changing heading.
04:E95A   8   8   DEC $36           ; Decrement the counter from 60 and leave on negative, normally call 61.
04:E95C   8   8   BPL $04:E963
04:E95E   8   8   LDA #$02
04:E960   8   8   STA $02           ; Switch to final flight for the next call.
04:E962   8   8   RTS
```

### 04:E963

Update steering and terminal motion.

```asm
; Source    M   X   Instruction       Interpretation
04:E963   8   8   DEC $3D           ; Count toward the two-call steering interval.
04:E965   8   8   BNE $04:E98E
04:E967   8   8   LDA #$02
04:E969   8   8   STA $3D
04:E96B   8   8   JSL $04D308       ; Compute a target heading from player position.
04:E96F   8   8   CMP $3A
04:E971   8   8   BNE $04:E97A
04:E973   8   8   JSR $EA13         ; On exact alignment load double velocity.
04:E976   8   8   STZ $36           ; Force expiry on the next decrement.
04:E978   8   8   BRA $04:E98B
```

### 04:E97A

Update steering and terminal motion.

```asm
; Source    M   X   Instruction       Interpretation
04:E97A   8   8   STA $0000
04:E97D   8   8   LDA $3A
04:E97F   8   8   STA $0002
04:E982   8   8   JSL $02E11F       ; Turn one heading step modulo 32.
04:E986   8   8   STA $3A
04:E988   8   8   JSR $EA29         ; Load ordinary velocity after turning.
04:E98B   8   8   JSR $EA45         ; Refresh orientation and sequence.
04:E98E   8   8   RTS
```

### 04:E98F

Update steering and terminal motion.

```asm
; Source    M   X   Instruction       Interpretation
04:E98F   8   8   SEP #$20
04:E991   8   8   JSR $EA13         ; Reload doubled velocity before each terminal move.
04:E994   8   8   JSL $02D78E       ; Integrate both axes.
04:E998   8   8   JSL $04C0F7       ; Check terrain.
04:E99C   8   8   LDA $2B
04:E99E   8   8   BEQ $04:E9A8
04:E9A0   8   8   JSL $04D6E0       ; On terrain contact request impact and mark for release. The caller still runs its post-step checks.
04:E9A4   8   8   LDA #$04
04:E9A6   8   8   STA $01
04:E9A8   8   8   RTS
```

### 04:E9AD

Test a per-row interval.

```asm
; Source    M   X   Instruction       Interpretation
04:E9AD   8   8   LDA $1F58
04:E9B0   8   8   BEQ $04:E9C6      ; Zero disables this test.
04:E9B2   8   8   LDX $08           ; Use the low Y byte as a row index.
04:E9B4   8   8   LDA $7FE000,X
04:E9B8   8   8   CMP $05
04:E9BA   8   8   BCS $04:E9C6      ; Require X strictly above the first byte.
04:E9BC   8   8   LDA $7FE100,X
04:E9C0   8   8   CMP $05
04:E9C2   8   8   BCC $04:E9C6      ; Require X at or below the second byte.
04:E9C4   8   8   SEC               ; Return carry set only inside the interval.
04:E9C5   8   8   RTS
```

### 04:E9C6

Test a per-row interval.

```asm
; Source    M   X   Instruction       Interpretation
04:E9C6   8   8   CLC               ; Test a per-row interval.
04:E9C7   8   8   RTS
```

### 04:EA13

Derive velocities and facing from the heading.

```asm
; Source    M   X   Instruction       Interpretation
04:EA13   8   8   SEP #$20
04:EA15   8   8   JSR $EA3D         ; Compute the vector index.
04:EA18   8   8   REP #$20
04:EA1A  16   8   LDA $E18E,X
04:EA1D  16   8   ASL A             ; Double each velocity component.
04:EA1E  16   8   STA $1A
04:EA20  16   8   LDA $E190,X
04:EA23  16   8   ASL A
04:EA24  16   8   STA $1C
04:EA26  16   8   SEP #$20
04:EA28   8   8   RTS
```

### 04:EA29

Derive velocities and facing from the heading.

```asm
; Source    M   X   Instruction       Interpretation
04:EA29   8   8   SEP #$20
04:EA2B   8   8   JSR $EA3D         ; Use the same index without doubling the values.
04:EA2E   8   8   REP #$20
04:EA30  16   8   LDA $E18E,X
04:EA33  16   8   STA $1A
04:EA35  16   8   LDA $E190,X
04:EA38  16   8   STA $1C
04:EA3A  16   8   SEP #$20
04:EA3C   8   8   RTS
```

### 04:EA3D

Derive velocities and facing from the heading.

```asm
; Source    M   X   Instruction       Interpretation
04:EA3D   8   8   SEP #$20
04:EA3F   8   8   LDA $3A
04:EA41   8   8   ASL A
04:EA42   8   8   ASL A
04:EA43   8   8   TAX               ; Multiply the heading by four in the byte index.
04:EA44   8   8   RTS
```

### 04:EA45

Derive velocities and facing from the heading.

```asm
; Source    M   X   Instruction       Interpretation
04:EA45   8   8   SEP #$20
04:EA47   8   8   LDA #$40
04:EA49   8   8   TRB $11           ; Clear orientation bits before testing the even heading.
04:EA4B   8   8   LDA #$80
04:EA4D   8   8   TRB $11
04:EA4F   8   8   LDA $3A
04:EA51   8   8   AND #$FE
04:EA53   8   8   BEQ $04:EA75
04:EA55   8   8   CMP #$17
04:EA57   8   8   BPL $04:EA75
04:EA59   8   8   CMP #$10
04:EA5B   8   8   BMI $04:EA63
04:EA5D   8   8   LDA #$80
04:EA5F   8   8   TSB $11
04:EA61   8   8   BRA $04:EA75
```

### 04:EA63

Derive velocities and facing from the heading.

```asm
; Source    M   X   Instruction       Interpretation
04:EA63   8   8   CMP #$0A          ; Derive velocities and facing from the heading.
04:EA65   8   8   BMI $04:EA71
04:EA67   8   8   LDA #$40
04:EA69   8   8   TSB $11
04:EA6B   8   8   LDA #$80
04:EA6D   8   8   TSB $11
04:EA6F   8   8   BRA $04:EA75
```

### 04:EA71

Derive velocities and facing from the heading.

```asm
; Source    M   X   Instruction       Interpretation
04:EA71   8   8   LDA #$40
04:EA73   8   8   TSB $11
04:EA75   8   8   LDA $3A
04:EA77   8   8   AND #$FE
04:EA79   8   8   AND #$0F
04:EA7B   8   8   LSR A
04:EA7C   8   8   TAX
04:EA7D   8   8   LDA $F157,X       ; Use bits 1 through 3 to choose one of eight selectors.
04:EA80   8   8   JSL $04B967       ; Select the new sequence.
04:EA84   8   8   RTS
```

### 80:DD20

Identify the separate producer directory.

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Use twice the type 3 ID to resolve a bank-$80 word.
```

### 80:FCDD

Follow the two actor bridges.

```asm
; Source    M   X   Instruction       Interpretation
80:FCDD   8   8   JSL $05939E       ; Enter Sigma at $05:939E.
80:FCE1   8   8   RTS
```

### 80:FCE2

Follow the two actor bridges.

```asm
; Source    M   X   Instruction       Interpretation
80:FCE2   8   8   JSL $059904       ; Enter the converted actor at $05:9904.
80:FCE6   8   8   RTS
```

### 05:97EF

Change the producer identity.

```asm
; Source    M   X   Instruction       Interpretation
05:97EF   8   8   LDA #$5F
05:97F1   8   8   STA $0A           ; Rewrite the same actor to $5F.
05:97F3   8   8   STZ $01           ; Reset the lifecycle, action, substate and display byte.
05:97F5   8   8   STZ $02
05:97F7   8   8   STZ $03
05:97F9   8   8   STZ $0E
05:97FB   8   8   RTL
```

### 05:9579

Publish first actor state.

```asm
; Source    M   X   Instruction       Interpretation
05:9579   8   8   LDA $01
05:957B   8   8   STA $1F54         ; Copy the main state.
05:957E   8   8   LDA $02
05:9580   8   8   STA $1F55         ; Publish the action tested by subtype zero.
05:9583   8   8   LDA $03
05:9585   8   8   STA $1F56
05:9588   8   8   JML $04B94A       ; Advance the actor sequence.
```

### 05:9BA3

Publish second actor state.

```asm
; Source    M   X   Instruction       Interpretation
05:9BA3   8   8   LDA $01
05:9BA5   8   8   STA $1F54         ; Update the shared main state.
05:9BA8   8   8   LDA $02
05:9BAA   8   8   STA $1F55
05:9BAD   8   8   LDA $03
05:9BAF   8   8   STA $1F56
05:9BB2   8   8   JML $04B94A       ; Advance the actor sequence.
```

### 05:94A4

Request the attached part.

```asm
; Source    M   X   Instruction       Interpretation
05:94A4   8   8   JSR $985D         ; Try subtype zero.
```

### 05:95E9

Request a horizontal shot.

```asm
; Source    M   X   Instruction       Interpretation
05:95E9   8   8   JSR $987F         ; Try subtype 2.
```

### 05:96A4

Request a rising shot.

```asm
; Source    M   X   Instruction       Interpretation
05:96A4   8   8   JMP $986D         ; Tail jump to the subtype 4 allocator.
```

### 05:985D

Try subtype zero.

```asm
; Source    M   X   Instruction       Interpretation
05:985D   8   8   REP #$10
05:985F   8  16   JSL $02D8DE       ; Search for a projectile record.
05:9863   8  16   BNE $05:9896
05:9865   8  16   JSR $9899         ; Initialize common fields on success.
05:9868   8  16   STZ $000B,X       ; Clear the subtype.
05:986B   8  16   BRA $05:9896
```

### 05:986D

Try subtype 4.

```asm
; Source    M   X   Instruction       Interpretation
05:986D   8   8   REP #$10
05:986F   8  16   JSL $02D8DE       ; Search for a projectile record.
05:9873   8  16   BNE $05:9896
05:9875   8  16   JSR $9899         ; Set common fields only on success.
05:9878   8  16   LDA #$04
05:987A   8  16   STA $000B,X       ; Select the rising subtype.
05:987D   8  16   BRA $05:9896
```

### 05:987F

Try subtype 2.

```asm
; Source    M   X   Instruction       Interpretation
05:987F   8   8   REP #$10
05:9881   8  16   JSL $02D8DE       ; Search for a projectile record.
05:9885   8  16   BNE $05:9896      ; Skip the spawn and decrement on failure.
05:9887   8  16   JSR $9899         ; Initialize common fields.
05:988A   8  16   LDA #$02
05:988C   8  16   STA $000B,X
05:988F   8  16   LDA $3A
05:9891   8  16   STA $0037,X       ; Copy the launch pattern.
05:9894   8  16   DEC $3A           ; Consume the pattern only on success.
05:9896   8  16   SEP #$30          ; Restore both widths.
05:9898   8   8   RTS
```

### 05:9899

Initialize the first three subtypes.

```asm
; Source    M   X   Instruction       Interpretation
05:9899   8  16   REP #$10
05:989B   8  16   INC $0000,X       ; Activate the slot.
05:989E   8  16   LDA #$2C
05:98A0   8  16   STA $000A,X       ; Give the projectile ID $2C.
05:98A3   8  16   LDA $11
05:98A5   8  16   ORA $38
05:98A7   8  16   CLC
05:98A8   8  16   ADC #$02
05:98AA   8  16   STA $0011,X       ; Combine owner +$11 and +$38, then add two.
05:98AD   8  16   LDA $18
05:98AF   8  16   STA $0018,X
05:98B2   8  16   LDA $16
05:98B4   8  16   STA $0016,X
05:98B7   8  16   REP #$20
05:98B9  16  16   LDA $05
05:98BB  16  16   STA $0005,X       ; Copy both position words.
05:98BE  16  16   LDA $08
05:98C0  16  16   STA $0008,X
05:98C3  16  16   TDC
05:98C4  16  16   STA $0038,X       ; Store the owner direct page at projectile +$38.
05:98C7  16  16   SEP #$20
05:98C9   8  16   RTS
```

### 05:9B5A

Check for the periodic shot.

```asm
; Source    M   X   Instruction       Interpretation
05:9B5A   8   8   JSR $9F10         ; Invoke the subtype 6 gate.
```

### 05:9D13

Compare simultaneous and staggered requests.

```asm
; Source    M   X   Instruction       Interpretation
05:9D13   8   8   JSR $9EF9         ; Try subtype 8.
05:9D16   8   8   DEC $3A           ; Consume an index even on failure.
05:9D18   8   8   JSR $9EF9         ; Try the next index.
05:9D1B   8   8   DEC $3A
05:9D1D   8   8   JSR $9EF9         ; Make the third attempt.
05:9D20   8   8   DEC $3A
05:9D22   8   8   JSR $9EF9         ; Make the fourth attempt.
05:9D25   8   8   DEC $3A
05:9D27   8   8   LDA #$06
05:9D29   8   8   STA $03
05:9D2B   8   8   RTS
```

### 05:9D2C

Compare simultaneous and staggered requests.

```asm
; Source    M   X   Instruction       Interpretation
05:9D2C   8   8   LDA $39           ; The alternate path waits for a countdown of zero.
05:9D2E   8   8   BEQ $05:9D33
05:9D30   8   8   DEC $39
05:9D32   8   8   RTS
```

### 05:9D33

Compare simultaneous and staggered requests.

```asm
; Source    M   X   Instruction       Interpretation
05:9D33   8   8   JSR $9EF9         ; Try one shot.
05:9D36   8   8   LDA #$14
05:9D38   8   8   STA $39           ; Reload 20 waiting updates.
05:9D3A   8   8   DEC $3A           ; Consume one index even on failure.
05:9D3C   8   8   BPL $05:9D42
05:9D3E   8   8   LDA #$06
05:9D40   8   8   STA $03
05:9D42   8   8   RTS
```

### 05:9EF9

Try subtype 8.

```asm
; Source    M   X   Instruction       Interpretation
05:9EF9   8   8   REP #$10
05:9EFB   8  16   JSL $02D8DE       ; Search for a projectile record.
05:9EFF   8  16   BNE $05:9F31
05:9F01   8  16   JSR $9F34         ; Initialize on success.
05:9F04   8  16   LDA #$08
05:9F06   8  16   STA $000B,X
05:9F09   8  16   LDA $3A
05:9F0B   8  16   STA $0037,X       ; Transfer the owner index.
05:9F0E   8  16   BRA $05:9F31
```

### 05:9F10

Try subtype 6.

```asm
; Source    M   X   Instruction       Interpretation
05:9F10   8   8   LDA $09CC
05:9F13   8   8   AND #$7F          ; Require all seven low clock bits clear.
05:9F15   8   8   BNE $05:9F31
05:9F17   8   8   REP #$10
05:9F19   8  16   JSL $02D8DE       ; Search for a projectile record.
05:9F1D   8  16   BNE $05:9F31
05:9F1F   8  16   JSR $9F34         ; Set common fields on success.
05:9F22   8  16   LDA #$06
05:9F24   8  16   STA $000B,X
05:9F27   8  16   LDA $35
05:9F29   8  16   STA $0037,X       ; Copy the current launch index.
05:9F2C   8  16   INC A
05:9F2D   8  16   AND #$03
05:9F2F   8  16   STA $35           ; Advance modulo four only on success.
05:9F31   8  16   SEP #$30
05:9F33   8   8   RTS
```

### 05:9F34

Initialize the last two subtypes.

```asm
; Source    M   X   Instruction       Interpretation
05:9F34   8  16   REP #$10
05:9F36   8  16   INC $0000,X
05:9F39   8  16   LDA #$2C
05:9F3B   8  16   STA $000A,X       ; Use the same projectile ID.
05:9F3E   8  16   LDA $16
05:9F40   8  16   STA $0016,X
05:9F43   8  16   LDA $11
05:9F45   8  16   ORA $38
05:9F47   8  16   ORA #$30
05:9F49   8  16   STA $0011,X       ; Combine the two owner flag bytes and force $30.
05:9F4C   8  16   STZ $0018,X       ; Clear local +$18.
05:9F4F   8  16   REP #$20
05:9F51  16  16   LDA $05
05:9F53  16  16   STA $0005,X
05:9F56  16  16   LDA $08
05:9F58  16  16   STA $0008,X
05:9F5B  16  16   TDC
05:9F5C  16  16   STA $0038,X       ; Store the owner direct page.
05:9F5F  16  16   SEP #$20
05:9F61   8  16   RTS
```

## Sources

- `docs/bosses/X3.md`
- `docs/parity/native-code/x3/x3-event-20.md`
- `docs/parity/native-code/x3/x3-gravity-beetle.md`
- `docs/parity/native-code/x3/x3-crush-crawfish.md`
- `EnemyExtractor/PlayerWeaponExtractor.TornadoFang.cs`

## Open questions

- Absolute data references use the inferred $06 data bank based on the shared X3 descriptor and vector layout and the supplied table contents. The complete DBR setup chain was not traced.
- Only the actor dispatch, selected producers and shared state writes are shown. Full actor path reachability, shared reaction handlers, collision outcomes and clock alignment require more work.
- No runtime replay verified slot pressure, update order of newly created copies or actual visibility. No direct stage placement is assigned to this projectile pool.

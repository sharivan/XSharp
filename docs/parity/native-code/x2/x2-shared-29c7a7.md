# X2 — Zero encounter and alternate scene use different animation and projectile clocks

Entry `$29:C7A7` at file offset `$14C7A7` in the unheadered image. The near wrapper turns a long call to $08:C673 into an RTS. Thirty direct JSR sites in bank $29 belong to the stage 05 replacement controller, including two scene synchronizers. D points at type 3 $68 and DBR is normally $06. Flags are tested before advancement. Combat selects and advances script three on its first visit. The complete-parts scene selects it without advancing until the next visit. This shifts all three projectile requests by one visit relative to the start of the respective actions. The scene leaves immediately after the third request, while combat waits for a negative flag.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 $68 D | +$01 | 3 | Mode, action and local step. Mode six and eight share six tail destinations at different action offsets. | `29:BA4F`, `29:BA5E`, `29:BB78`, `29:BCEE`, `29:C0D4`, `29:C3EC` |
| Type 3 $68 D | +$0F | 1 | Current flags, bit six for a projectile or follower marker and bit seven for terminal test and redirection. | `29:BE49`, `29:BE71`, `29:BEA2`, `29:C26B`, `29:C4D0`, `08:C686` |
| Type 3 $68 D | +$13 | 1 | Advances remaining in a record. The wrapper may run immediately after selection. | `08:C677`, `08:C6C7`, `29:C7A7` |
| Type 3 $68 D | +$14 | 2 | Current record word in bank $2F for the next advance. | `08:C681`, `08:C68A`, `08:C6C1` |
| Type 3 $68 D | +$16 | 2 | Sheet $3A and marked image byte. | `00:DA32`, `08:C6A5`, `08:C6D6` |
| Type 3 $68 D | +$33 | 1 | Reused for waits and signed contact counts. Zero can release, or a negative result can be required. | `29:BBA1`, `29:BBAE`, `29:BBEA`, `29:C296`, `29:C358` |
| Type 3 $68 D | +$3C | 1 | Intermediate contact reset. With the observed write of 20, one decrement returns to flight. | `29:BBF9`, `29:BBFF`, `29:BC01`, `29:BC18` |
| Type 3 $68 D | +$3D | 2 | Previous primary and secondary scene bytes, refreshed after the tick. | `29:C6DB`, `29:C6E4`, `29:C703`, `29:C708`, `29:C738`, `29:C73D` |
| Low WRAM | $1FD6 | 3 | Three part records. Both tests require all three high bits. | `29:BBBB`, `29:BBBE`, `29:BBC1`, `29:BC23`, `29:BC26`, `29:BC29` |
| Low WRAM | $1F3F | 1 | Busy bit seven. The complete-parts triple request waits for it to clear. | `29:BC48`, `29:C0FC`, `29:C256` |
| Low WRAM | $1F50 | 2 | Primary selector and secondary override. Projectile $2E instead pauses advancement on a nonzero secondary in $2A:EA34. | `29:C6D6`, `29:C6E1`, `29:C6F4`, `29:C70B`, `29:C716`, `29:C72F` |
| Bank $2F | $E489 | 52 | Sheet $3A starts with 26 relative words. The first script begins at $E4BD. | `08:C6A5`, `08:C6BD`, `29:BB6B` |
| Bank $2F | $E4CD | 26 | Script two. Advance 12 exposes bit six, 41 exposes bit seven. Terminal redirects to itself. | `29:BE39`, `29:BE49`, `29:BE71`, `08:C6BD` |
| Bank $2F | $E4E7 | 65 | Script three. Advances 12,39,59 expose bit six for one advance each. Advance 93 exposes bit seven. Terminal redirects to itself. | `29:BE92`, `29:C261`, `29:C265`, `08:C6BD` |
| Bank $2F | $E528 | 23 | Script four. Three initial counts, bit six at advance 23 and bit seven at 24. Mode eight can replace it before the first decrement. | `29:BEEC`, `29:C4CB`, `29:C4D0`, `08:C6BD` |
| Bank $2F | $E55A | 29 | Script eight. Bit six at advance 11, terminal at 34. | `29:BFE4`, `29:BFEC`, `08:C6BD` |
| Bank $2F | $E57C | 16 | Scripts $0A and $0B have durations 144+5 and 5+7, matching zero and one with different pose indices. | `29:C723`, `29:C72B`, `08:C6BD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2F:A0AE` | `89 E4 2F` | encoded | `2F:E489` | `08:C6A5` | Sheet $3A relative selector directory. |
| `29:BA4D` | `4F BA` | `29` | `29:BA4F` | `29:BA49` | Retained parameter zero. |
| `29:BA54` | `5E BA` | `29` | `29:BA5E` | `29:BA51` | Introduction. |
| `29:BA56` | `E6 BC` | `29` | `29:BCE6` | `29:BA51` | Combat. |
| `29:BA58` | `CE C0` | `29` | `29:C0CE` | `29:BA51` | Immediate RTS. |
| `29:BA5A` | `CF C0` | `29` | `29:C0CF` | `29:BA51` | Complete-parts scene. |
| `29:BA5C` | `E7 C3` | `29` | `29:C3E7` | `29:BA51` | Low-HP scene. |
| `29:BA63` | `6F BA` | `29` | `29:BA6F` | `29:BA60` | Introduction actions. Offset $00. |
| `29:BA65` | `D6 BA` | `29` | `29:BAD6` | `29:BA60` | Introduction actions. Offset $02. |
| `29:BA67` | `08 BB` | `29` | `29:BB08` | `29:BA60` | Introduction actions. Offset $04. |
| `29:BA69` | `21 BB` | `29` | `29:BB21` | `29:BA60` | Introduction actions. Offset $06. |
| `29:BA6B` | `73 BB` | `29` | `29:BB73` | `29:BA60` | Introduction actions. Offset $08. |
| `29:BA6D` | `B2 BC` | `29` | `29:BCB2` | `29:BA60` | Introduction actions. Offset $0A. |
| `00:DA30` | `4D A3` | `06` | `06:A34D` | `00:DA2F` | Two-byte type 3 defaults, indexed from ID one. |
| `29:BB82` | `92 BB` | `29` | `29:BB92` | `29:BB7A` | Introduction action eight step $00. |
| `29:BB84` | `A4 BB` | `29` | `29:BBA4` | `29:BB7A` | Introduction action eight step $02. |
| `29:BB86` | `D1 BB` | `29` | `29:BBD1` | `29:BB7A` | Introduction action eight step $04. |
| `29:BB88` | `FF BB` | `29` | `29:BBFF` | `29:BB7A` | Introduction action eight step $06. |
| `29:BB8A` | `1E BC` | `29` | `29:BC1E` | `29:BB7A` | Introduction action eight step $08. |
| `29:BB8C` | `48 BC` | `29` | `29:BC48` | `29:BB7A` | Introduction action eight step $0A. |
| `29:BB8E` | `59 BC` | `29` | `29:BC59` | `29:BB7A` | Introduction action eight step $0C. |
| `29:BB90` | `7C BC` | `29` | `29:BC7C` | `29:BB7A` | Introduction action eight step $0E. |
| `29:BD7F` | `8B BD` | `29` | `29:BD8B` | `29:BCF0` | Combat action $00. |
| `29:BD81` | `28 BE` | `29` | `29:BE28` | `29:BCF0` | Combat action $02. |
| `29:BD83` | `7D BE` | `29` | `29:BE7D` | `29:BCF0` | Combat action $04. |
| `29:BD85` | `DB BE` | `29` | `29:BEDB` | `29:BCF0` | Combat action $06. |
| `29:BD87` | `A8 BF` | `29` | `29:BFA8` | `29:BCF0` | Combat action $08. |
| `29:BD89` | `A1 C0` | `29` | `29:C0A1` | `29:BCF0` | Combat action $0A. |
| `29:BD90` | `94 BD` | `29` | `29:BD94` | `29:BD8D` | Combat choice. Offset $00. |
| `29:BD92` | `A8 BD` | `29` | `29:BDA8` | `29:BD8D` | Combat choice. Offset $02. |
| `29:BE2D` | `33 BE` | `29` | `29:BE33` | `29:BE2A` | Single request. Offset $00. |
| `29:BE2F` | `49 BE` | `29` | `29:BE49` | `29:BE2A` | Single request. Offset $02. |
| `29:BE31` | `71 BE` | `29` | `29:BE71` | `29:BE2A` | Single request. Offset $04. |
| `29:BE82` | `8C BE` | `29` | `29:BE8C` | `29:BE7F` | Combat triple request. Offset $00. |
| `29:BE84` | `A2 BE` | `29` | `29:BEA2` | `29:BE7F` | Combat triple request. Offset $02. |
| `29:BE86` | `B1 BE` | `29` | `29:BEB1` | `29:BE7F` | Combat triple request. Offset $04. |
| `29:BE88` | `C0 BE` | `29` | `29:BEC0` | `29:BE7F` | Combat triple request. Offset $06. |
| `29:BE8A` | `CF BE` | `29` | `29:BECF` | `29:BE7F` | Combat triple request. Offset $08. |
| `29:BEE0` | `E6 BE` | `29` | `29:BEE6` | `29:BEDD` | Combat action six. Offset $00. |
| `29:BEE2` | `1C BF` | `29` | `29:BF1C` | `29:BEDD` | Combat action six. Offset $02. |
| `29:BEE4` | `3E BF` | `29` | `29:BF3E` | `29:BEDD` | Combat action six. Offset $04. |
| `29:BFAD` | `E6 BE` | `29` | `29:BEE6` | `29:BFAA` | Combat action eight. Offset $00. |
| `29:BFAF` | `1C BF` | `29` | `29:BF1C` | `29:BFAA` | Combat action eight. Offset $02. |
| `29:BFB1` | `B9 BF` | `29` | `29:BFB9` | `29:BFAA` | Combat action eight. Offset $04. |
| `29:BFB3` | `EC BF` | `29` | `29:BFEC` | `29:BFAA` | Combat action eight. Offset $06. |
| `29:BFB5` | `38 C0` | `29` | `29:C038` | `29:BFAA` | Combat action eight. Offset $08. |
| `29:BFB7` | `95 C0` | `29` | `29:C095` | `29:BFAA` | Combat action eight. Offset $0A. |
| `29:C0A6` | `AA C0` | `29` | `29:C0AA` | `29:C0A3` | Combat action $0A. Offset $00. |
| `29:C0A8` | `BE C0` | `29` | `29:C0BE` | `29:C0A3` | Combat action $0A. Offset $02. |
| `29:C0DE` | `FC C0` | `29` | `29:C0FC` | `29:C0D6` | Scene mode 6, action $00. |
| `29:C0E0` | `4B C1` | `29` | `29:C14B` | `29:C0D6` | Scene mode 6, action $02. |
| `29:C0E2` | `74 C1` | `29` | `29:C174` | `29:C0D6` | Scene mode 6, action $04. |
| `29:C0E4` | `9D C1` | `29` | `29:C19D` | `29:C0D6` | Scene mode 6, action $06. |
| `29:C0E6` | `F6 C1` | `29` | `29:C1F6` | `29:C0D6` | Scene mode 6, action $08. |
| `29:C0E8` | `24 C2` | `29` | `29:C224` | `29:C0D6` | Scene mode 6, action $0A. |
| `29:C0EA` | `49 C2` | `29` | `29:C249` | `29:C0D6` | Scene mode 6, action $0C. |
| `29:C0EC` | `A2 C2` | `29` | `29:C2A2` | `29:C0D6` | Scene mode 6, action $0E. |
| `29:C0EE` | `C0 C2` | `29` | `29:C2C0` | `29:C0D6` | Scene mode 6, action $10. |
| `29:C0F0` | `E4 C2` | `29` | `29:C2E4` | `29:C0D6` | Scene mode 6, action $12. |
| `29:C0F2` | `0C C3` | `29` | `29:C30C` | `29:C0D6` | Scene mode 6, action $14. |
| `29:C0F4` | `21 C3` | `29` | `29:C321` | `29:C0D6` | Scene mode 6, action $16. |
| `29:C0F6` | `58 C3` | `29` | `29:C358` | `29:C0D6` | Scene mode 6, action $18. |
| `29:C0F8` | `A4 C3` | `29` | `29:C3A4` | `29:C0D6` | Scene mode 6, action $1A. |
| `29:C0FA` | `C8 C3` | `29` | `29:C3C8` | `29:C0D6` | Scene mode 6, action $1C. |
| `29:C3FF` | `1F C4` | `29` | `29:C41F` | `29:C3EE` | Scene mode 8, action $00. |
| `29:C401` | `2B C4` | `29` | `29:C42B` | `29:C3EE` | Scene mode 8, action $02. |
| `29:C403` | `40 C4` | `29` | `29:C440` | `29:C3EE` | Scene mode 8, action $04. |
| `29:C405` | `8E C4` | `29` | `29:C48E` | `29:C3EE` | Scene mode 8, action $06. |
| `29:C407` | `B8 C4` | `29` | `29:C4B8` | `29:C3EE` | Scene mode 8, action $08. |
| `29:C409` | `D0 C4` | `29` | `29:C4D0` | `29:C3EE` | Scene mode 8, action $0A. |
| `29:C40B` | `F5 C4` | `29` | `29:C4F5` | `29:C3EE` | Scene mode 8, action $0C. |
| `29:C40D` | `19 C5` | `29` | `29:C519` | `29:C3EE` | Scene mode 8, action $0E. |
| `29:C40F` | `2F C5` | `29` | `29:C52F` | `29:C3EE` | Scene mode 8, action $10. |
| `29:C411` | `46 C5` | `29` | `29:C546` | `29:C3EE` | Scene mode 8, action $12. |
| `29:C413` | `E4 C2` | `29` | `29:C2E4` | `29:C3EE` | Scene mode 8, action $14. |
| `29:C415` | `0C C3` | `29` | `29:C30C` | `29:C3EE` | Scene mode 8, action $16. |
| `29:C417` | `21 C3` | `29` | `29:C321` | `29:C3EE` | Scene mode 8, action $18. |
| `29:C419` | `58 C3` | `29` | `29:C358` | `29:C3EE` | Scene mode 8, action $1A. |
| `29:C41B` | `A4 C3` | `29` | `29:C3A4` | `29:C3EE` | Scene mode 8, action $1C. |
| `29:C41D` | `C8 C3` | `29` | `29:C3C8` | `29:C3EE` | Scene mode 8, action $1E. |
| `29:C24E` | `56 C2` | `29` | `29:C256` | `29:C24B` | Mode six triple request. Offset $00. |
| `29:C250` | `6B C2` | `29` | `29:C26B` | `29:C24B` | Mode six triple request. Offset $02. |
| `29:C252` | `7A C2` | `29` | `29:C27A` | `29:C24B` | Mode six triple request. Offset $04. |
| `29:C254` | `89 C2` | `29` | `29:C289` | `29:C24B` | Mode six triple request. Offset $06. |
| `29:C7A8` | `73 C6 08` | encoded | `08:C673` | `29:C7A7` | Decrement the live duration, possibly resolving the next record. |
| `29:BB22` | `22 DA 00` | encoded | `00:DA22` | `29:BB21` | Inherited ID $68 selects sheet $3A and key $39. |
| `29:BB6C` | `90 C6 08` | encoded | `08:C690` | `29:BB6B` | Select zero once. |
| `29:BB7E` | `59 D8 00` | encoded | `00:D859` | `29:BB7D` | Submission is separate from advancement. |
| `29:BB98` | `C9 C5 29` | encoded | `29:C5C9` | `29:BB97` | Request projectile subtype eight before the part tests. |
| `29:BBD2` | `02 DA 00` | encoded | `00:DA02` | `29:BBD1` | Apply the vertical motion. |
| `29:BBE1` | `5E CD 08` | encoded | `08:CD5E` | `29:BBE0` | Sample terrain before examining bit two. |
| `29:BBFC` | `A7 C7` | `29` | `29:C7A7` | `29:BBFB` | Advance once on all joined paths. |
| `29:BC1B` | `A7 C7` | `29` | `29:C7A7` | `29:BC1A` | Advance on both paths. |
| `29:BC21` | `AC C7` | `29` | `29:C7AC` | `29:BC20` | Request dialogue $31 and a small companion as detailed by x2-shared-02e7b4. |
| `29:BC56` | `A7 C7` | `29` | `29:C7A7` | `29:BC55` | Advance while waiting and on the release visit. |
| `29:BC79` | `A7 C7` | `29` | `29:C7A7` | `29:BC78` | Advance even at expiry. |
| `29:BCD8` | `02 DD 08` | encoded | `08:DD02` | `29:BCD7` | Release the preceding gate. |
| `29:BCDE` | `90 C6 08` | encoded | `08:C690` | `29:BCDD` | Select nine without a wrapper call. |
| `29:BCE2` | `59 D8 00` | encoded | `00:D859` | `29:BCE1` | Submit the current pose. |
| `29:BCF4` | `52 D7 08` | encoded | `08:D752` | `29:BCF3` | Test player contact afterward. |
| `29:BD63` | `3C DC 08` | encoded | `08:DC3C` | `29:BD62` | Clear the shared capture state. |
| `29:BD77` | `90 C6 08` | encoded | `08:C690` | `29:BD76` | Select script $0C without advancing. |
| `29:BD7B` | `59 D8 00` | encoded | `00:D859` | `29:BD7A` | Submit once. |
| `29:BE25` | `A7 C7` | `29` | `29:C7A7` | `29:BE24` | Advance even after cancellation. |
| `29:BE3A` | `90 C6 08` | encoded | `08:C690` | `29:BE39` | Install script two, starting with 12. |
| `29:BE3E` | `25 F6 08` | encoded | `08:F625` | `29:BE3D` | Check facing before the marker. |
| `29:BE66` | `C9 C5 29` | encoded | `29:C5C9` | `29:BE65` | Request the projectile before advancing. |
| `29:BE6E` | `A7 C7` | `29` | `29:C7A7` | `29:BE6D` | An advance on visit 12 publishes the flag for visit 13. |
| `29:BE7A` | `A7 C7` | `29` | `29:C7A7` | `29:BE79` | At the terminal flag reset both action bytes and advance once more. |
| `29:BE93` | `90 C6 08` | encoded | `08:C690` | `29:BE92` | Select script three with an initial count of six. |
| `29:BE97` | `25 F6 08` | encoded | `08:F625` | `29:BE96` | Check facing and continue directly into the first marker gate. |
| `29:BEA7` | `73 C6` | `29` | `29:C673` | `29:BEA6` | Attempt the subtype through the same producer on both routes. |
| `29:BEAE` | `A7 C7` | `29` | `29:C7A7` | `29:BEAD` | Advance on both the waiting and requesting visits. |
| `29:BEB6` | `93 C6` | `29` | `29:C693` | `29:BEB5` | Attempt the subtype through the same producer on both routes. |
| `29:BEBD` | `A7 C7` | `29` | `29:C7A7` | `29:BEBC` | Advance on both the waiting and requesting visits. |
| `29:BEC5` | `B6 C6` | `29` | `29:C6B6` | `29:BEC4` | Attempt the subtype through the same producer on both routes. |
| `29:BECC` | `A7 C7` | `29` | `29:C7A7` | `29:BECB` | Advance on both the waiting and requesting visits. |
| `29:C270` | `73 C6` | `29` | `29:C673` | `29:C26F` | Attempt the subtype through the same producer on both routes. |
| `29:C277` | `A7 C7` | `29` | `29:C7A7` | `29:C276` | Advance on both the waiting and requesting visits. |
| `29:C27F` | `93 C6` | `29` | `29:C693` | `29:C27E` | Attempt the subtype through the same producer on both routes. |
| `29:C286` | `A7 C7` | `29` | `29:C7A7` | `29:C285` | Advance on both the waiting and requesting visits. |
| `29:C28E` | `B6 C6` | `29` | `29:C6B6` | `29:C28D` | Attempt the subtype through the same producer on both routes. |
| `29:C29F` | `A7 C7` | `29` | `29:C7A7` | `29:C29E` | Advance on both the waiting and requesting visits. |
| `29:BED8` | `A7 C7` | `29` | `29:C7A7` | `29:BED7` | Advance even after returning to action zero. |
| `29:BEED` | `90 C6 08` | encoded | `08:C690` | `29:BEEC` | Select script four before entering the common gate. |
| `29:BF32` | `90 C6 08` | encoded | `08:C690` | `29:BF31` | A negative flag switches to script five. |
| `29:BF36` | `A7 C7` | `29` | `29:C7A7` | `29:BF35` | Advance even on the selection visit. |
| `29:BF3A` | `31 C6` | `29` | `29:C631` | `29:BF39` | Build two small linked records, then return to the advance. |
| `29:BFA5` | `A7 C7` | `29` | `29:C7A7` | `29:BFA4` | The no-contact branch skips the two clears and still advances. |
| `29:BFE5` | `90 C6 08` | encoded | `08:C690` | `29:BFE4` | Select script eight on transition to step six. |
| `29:BFE9` | `A7 C7` | `29` | `29:C7A7` | `29:BFE8` | Advance at that transition and on ordinary motion. |
| `29:C031` | `0D C6 29` | encoded | `29:C60D` | `29:C030` | Request the small companion on the first eligible pass. |
| `29:C035` | `A7 C7` | `29` | `29:C7A7` | `29:C034` | Advance independently of allocation. |
| `29:C092` | `A7 C7` | `29` | `29:C7A7` | `29:C091` | Advance on all pair and delay branches. |
| `29:C09E` | `A7 C7` | `29` | `29:C7A7` | `29:C09D` | Tick even at expiry. |
| `29:C0B1` | `90 C6 08` | encoded | `08:C690` | `29:C0B0` | Select script $0C. |
| `29:C0CB` | `A7 C7` | `29` | `29:C7A7` | `29:C0CA` | Advance in either case. |
| `29:C0DA` | `59 D8 00` | encoded | `00:D859` | `29:C0D9` | Submit independently of whether it advanced. |
| `29:C3F8` | `40 C7` | `29` | `29:C740` | `29:C3F7` | Later actions can request a small effect. |
| `29:C3FB` | `59 D8 00` | encoded | `00:D859` | `29:C3FA` | Submit independently of advancement. |
| `29:C108` | `90 C6 08` | encoded | `08:C690` | `29:C107` | After release install script $0C. |
| `29:C148` | `A7 C7` | `29` | `29:C7A7` | `29:C147` | Shared tick on waiting and release paths. |
| `29:C262` | `90 C6 08` | encoded | `08:C690` | `29:C261` | When clear, select script three. |
| `29:C268` | `D6 C6` | `29` | `29:C6D6` | `29:C267` | Use the first edge-sensitive synchronizer. |
| `29:C2BA` | `AC C7` | `29` | `29:C7AC` | `29:C2B9` | Request dialogue $33 on the last. |
| `29:C2BD` | `A7 C7` | `29` | `29:C7A7` | `29:C2BC` | Tick even on the request visit. |
| `29:C355` | `A7 C7` | `29` | `29:C7A7` | `29:C354` | Shared tick. |
| `29:C39D` | `0B E1 08` | encoded | `08:E10B` | `29:C39C` | Submit the effect request. |
| `29:C3A1` | `A7 C7` | `29` | `29:C7A7` | `29:C3A0` | Then advance. |
| `29:C483` | `90 C6 08` | encoded | `08:C690` | `29:C482` | Select script nine. |
| `29:C48B` | `A7 C7` | `29` | `29:C7A7` | `29:C48A` | Advance on wait and both transition branches. |
| `29:C4CC` | `90 C6 08` | encoded | `08:C690` | `29:C4CB` | Select script four without advancing. |
| `29:C4DB` | `90 C6 08` | encoded | `08:C690` | `29:C4DA` | Ordinary initial flags zero replace the unadvanced script four with six. |
| `29:C4EC` | `31 C6` | `29` | `29:C631` | `29:C4EB` | Set up followers without waiting for the script-four marker. |
| `29:C52C` | `A7 C7` | `29` | `29:C7A7` | `29:C52B` | Tick even on transition. |
| `29:C53A` | `1E 85 00` | encoded | `00:851E` | `29:C539` | Submit command $5B. |
| `29:C540` | `AC C7` | `29` | `29:C7AC` | `29:C53F` | Request dialogue $34. |
| `29:C543` | `A7 C7` | `29` | `29:C7A7` | `29:C542` | Tick on both paths. |
| `29:C56E` | `0B C7` | `29` | `29:C70B` | `29:C56D` | Use the second synchronizer. |
| `29:C6EF` | `90 C6 08` | encoded | `08:C690` | `29:C6EE` | A change to one selects one. |
| `29:C6FA` | `90 C6 08` | encoded | `08:C690` | `29:C6F9` | Otherwise select zero for a changed value other than one. |
| `29:C6FE` | `A7 C7` | `29` | `29:C7A7` | `29:C6FD` | Always advance before caching the two bytes. |
| `29:C724` | `90 C6 08` | encoded | `08:C690` | `29:C723` | A change to one selects $0B. |
| `29:C72C` | `90 C6 08` | encoded | `08:C690` | `29:C72B` | Other changes or a secondary rising edge select $0A. |
| `29:C733` | `A7 C7` | `29` | `29:C7A7` | `29:C732` | Advance even when the secondary remains nonzero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:C7A7

Entry with byte registers on the illustrated paths. The wrapper saves nothing itself.

```asm
; Source    M   X   Instruction       Interpretation
29:C7A7   8   8   JSL $08C673       ; Decrement the live duration, possibly resolving the next record.
29:C7AB   8   8   RTS               ; Return near. The long service has already restored P, DBR and D. No drawing or projectile request here.
```

### 08:C673

Countdown service in x2-service-08c690.

```asm
; Source    M   X   Instruction       Interpretation
08:C673   8   8   PHP               ; Save the caller flags before narrowing both widths.
08:C674   8   8   PHB
08:C675   8   8   SEP #$30
08:C677   8   8   DEC $13           ; Zero wraps to 255, delaying a new record.
08:C679   8   8   BNE $08:C6D8      ; A positive remaining count bypasses the record load. A, X and Y survive on the byte path.
08:C67B   8   8   LDA #$2F          ; Select the script data bank on expiry.
08:C67D   8   8   PHA
08:C67E   8   8   PLB
08:C67F   8   8   REP #$21
08:C681  16   8   LDA $14
08:C683  16   8   ADC #$0003        ; Move the word cursor forward three bytes.
08:C686  16   8   LDY $0F           ; The live flag byte controls redirection.
08:C688  16   8   BPL $08:C6C1
08:C68A  16   8   STA $14
08:C68C  16   8   ADC ($14)         ; Add the signed displacement from its own location for terminal rows.
08:C68E  16   8   BRA $08:C6C1
```

### 08:C6A5

Selection in the same service.

```asm
; Source    M   X   Instruction       Interpretation
08:C6A5  16  16   LDA $2FA000,X     ; Sheet $3A indexes a long pointer with displacement $AE.
08:C6A9  16  16   STA $14
```

### 08:C6BD

Record load and status restore. On expiry the join at $C6C1 still has byte indices, which does not change its operand.

```asm
; Source    M   X   Instruction       Interpretation
08:C6BD  16  16   LDA ($14),Y       ; Read the relative word at twice the selector.
08:C6BF  16  16   ADC $14
08:C6C1  16  16   STA $14           ; Store the cursor for the selected or advanced record.
08:C6C3  16  16   SEP #$30
08:C6C5   8   8   LDA ($14)
08:C6C7   8   8   STA $13           ; Reload duration.
08:C6C9   8   8   LDY #$01
08:C6CB   8   8   LDA ($14),Y
08:C6CD   8   8   STA $0F           ; Publish the live flags.
08:C6CF   8   8   INY
08:C6D0   8   8   LDA ($14),Y
08:C6D2   8   8   STA $17
08:C6D4   8   8   LDA #$80
08:C6D6   8   8   TSB $17           ; Set the pending bit on the pose. A low is $80, Y=2 and byte X is unchanged by advancement.
08:C6D8   8   8   PLB
08:C6D9   8   8   PLP               ; Restore all status bits. An immediately following branch cannot infer expiry from Z.
```

### 29:8000

Route gate in x2-pool-fa37-2e. Stage 05 row 47 starts as type 3 $08.

```asm
; Source    M   X   Instruction       Interpretation
29:8000   8   8   LDA $1FAE
29:8003   8   8   CMP #$04          ; Only variant four takes the rewrite.
29:8005   8   8   BNE $29:800C
29:8007   8   8   LDA #$68
29:8009   8   8   STA $0A           ; Change the ID in place and return. Do not run the new controller on this call.
29:800B   8   8   RTL
```

### 29:BA44

Replacement actor. The known placement has parameter zero.

```asm
; Source    M   X   Instruction       Interpretation
29:BA44   8   8   LDA $0B
29:BA46   8   8   AND #$7F          ; Mask the high parameter bit.
29:BA48   8   8   TAX
29:BA49   8   8   JSR ($BA4D,X)     ; Use byte displacement zero on this route.
29:BA4C   8   8   RTL
```

### 29:BA4F

Top-level mode table.

```asm
; Source    M   X   Instruction       Interpretation
29:BA4F   8   8   LDX $01
29:BA51   8   8   JMP ($BA54,X)     ; Index with the even byte at +$01.
```

### 29:BA5E

Introduction actions.

```asm
; Source    M   X   Instruction       Interpretation
29:BA5E   8   8   LDX $02
29:BA60   8   8   JMP ($BA63,X)     ; Index by the action or substep byte, without doubling.
```

### 29:BB21

Entry setup.

```asm
; Source    M   X   Instruction       Interpretation
29:BB21   8   8   JSL $00DA22       ; Inherited ID $68 selects sheet $3A and key $39.
29:BB25   8   8   STZ $01           ; Keep mode zero while entering action eight.
29:BB27   8   8   LDA #$08
29:BB29   8   8   STA $02
29:BB2B   8   8   STZ $03           ; Start at substep zero.
```

### 00:DA2A

Actor defaults.

```asm
; Source    M   X   Instruction       Interpretation
00:DA2A   8   8   LDA $0A
00:DA2C   8   8   DEC A
00:DA2D   8   8   ASL A             ; Offset $CE for ID $68.
00:DA2E   8   8   TAX
00:DA2F   8   8   LDA $A34D,X       ; DBR $06 supplies $3A at $A41B.
00:DA32   8   8   STA $16           ; Record the sheet.
00:DA34   8   8   LDA $A34E,X
```

### 29:BB69

Setup falls through to the action-eight subtable.

```asm
; Source    M   X   Instruction       Interpretation
29:BB69   8   8   LDA #$00
29:BB6B   8   8   JSL $08C690       ; Select zero once.
29:BB6F   8   8   LDA #$14
29:BB71   8   8   STA $33           ; Initial 20 is replaced immediately on the normal path.
29:BB73   8   8   LDA #$7F
29:BB75   8   8   STA $1F4F
29:BB78   8   8   LDX $03
29:BB7A   8   8   JSR ($BB82,X)     ; Run the introduction step.
29:BB7D   8   8   JSL $00D859       ; Submission is separate from advancement.
29:BB81   8   8   RTS
```

### 29:BB92

First visit.

```asm
; Source    M   X   Instruction       Interpretation
29:BB92   8   8   LDA #$08
29:BB94   8   8   STA $0000
29:BB97   8   8   JSL $29C5C9       ; Request projectile subtype eight before the part tests.
29:BB9B   8   8   LDA #$02
29:BB9D   8   8   STA $03
29:BB9F   8   8   LDA #$C8
29:BBA1   8   8   STA $33           ; Wait 200 later visits without advancing script zero.
29:BBA3   8   8   RTS
```

### 29:BBA4

Countdown expiry and first part test.

```asm
; Source    M   X   Instruction       Interpretation
29:BBA4   8   8   DEC $33
29:BBA6   8   8   BNE $29:BBD0      ; Stay here until post-decrement zero.
29:BBA8   8   8   LDA #$04
29:BBAA   8   8   STA $03
29:BBAC   8   8   LDA #$07
29:BBAE   8   8   STA $33           ; Seven nonnegative decrements precede the negative one.
29:BBB0   8   8   REP #$20
29:BBB2  16   8   LDA #$FA00
29:BBB5  16   8   STA $1C           ; Initialize both velocity words to $FA00.
29:BBB7  16   8   STA $1A
29:BBB9  16   8   SEP #$20
29:BBBB   8   8   LDA $1FD6         ; Combine the three inventory bytes.
29:BBBE   8   8   AND $1FD7
29:BBC1   8   8   AND $1FD8
29:BBC4   8   8   BPL $29:BBD0      ; All three high bits must be set to affect the presentation.
29:BBC6   8   8   INC $1F57         ; Set the scene indication by incrementing.
29:BBC9   8   8   LDA $11
29:BBCB   8   8   CLC
29:BBCC   8   8   ADC #$02          ; Add two to the current attribute byte.
29:BBCE   8   8   STA $11
29:BBD0   8   8   RTS
```

### 29:BBD1

Flight and qualifying contact.

```asm
; Source    M   X   Instruction       Interpretation
29:BBD1   8   8   JSL $00DA02       ; Apply the vertical motion.
29:BBD5   8   8   REP #$20
29:BBD7  16   8   LDA $08
29:BBD9  16   8   CMP #$0150
29:BBDC  16   8   SEP #$20
29:BBDE   8   8   BMI $29:BBFB      ; A negative Y comparison skips terrain but still advances.
29:BBE0   8   8   JSL $08CD5E       ; Sample terrain before examining bit two.
29:BBE4   8   8   LDA $2B
29:BBE6   8   8   AND #$04
29:BBE8   8   8   BEQ $29:BBFB      ; No floor also advances.
29:BBEA   8   8   DEC $33           ; Count qualifying contacts only.
29:BBEC   8   8   BPL $29:BBF3
29:BBEE   8   8   LDA #$08
29:BBF0   8   8   STA $03           ; Negative enters the dialogue request without a final tick.
29:BBF2   8   8   RTS
```

### 29:BBF3

First seven qualifying contacts.

```asm
; Source    M   X   Instruction       Interpretation
29:BBF3   8   8   LDA #$06
29:BBF5   8   8   STA $03           ; Select the reset step.
29:BBF7   8   8   LDA #$14
29:BBF9   8   8   STA $3C           ; Load 20.
29:BBFB   8   8   JSR $C7A7         ; Advance once on all joined paths.
29:BBFE   8   8   RTS
```

### 29:BBFF

The reset path normally runs only once per intermediate contact.

```asm
; Source    M   X   Instruction       Interpretation
29:BBFF   8   8   DEC $3C
29:BC01   8   8   BEQ $29:BC1A      ; Only a post-decrement zero skips the reset. A freshly loaded 20 becomes 19.
29:BC03   8   8   REP #$20
29:BC05  16   8   LDA #$00E0
29:BC08  16   8   STA $08           ; Replace integer Y with $00E0.
29:BC0A  16   8   LDA $1A
29:BC0C  16   8   SEC
29:BC0D  16   8   SBC #$0180        ; Subtract $0180 from the X word used as a speed accumulator.
29:BC10  16   8   STA $1A
29:BC12  16   8   STA $1C           ; Use the same result for vertical speed.
29:BC14  16   8   SEP #$20
29:BC16   8   8   LDA #$04
29:BC18   8   8   STA $03           ; Restore flight on this visit.
29:BC1A   8   8   JSR $C7A7         ; Advance on both paths.
29:BC1D   8   8   RTS
```

### 29:BC1E

Recheck parts after the request, independently of the first decision.

```asm
; Source    M   X   Instruction       Interpretation
29:BC1E   8   8   LDA #$31
29:BC20   8   8   JSR $C7AC         ; Request dialogue $31 and a small companion as detailed by x2-shared-02e7b4.
29:BC23   8   8   LDA $1FD6         ; Read all three bytes again.
29:BC26   8   8   AND $1FD7
29:BC29   8   8   AND $1FD8
29:BC2C   8   8   BPL $29:BC43      ; A missing high bit stays in the introduction.
29:BC2E   8   8   LDA #$13
29:BC30   8   8   STA $00C1
29:BC33   8   8   STZ $00C2
29:BC36   8   8   STZ $00C9
29:BC39   8   8   STZ $00CA
29:BC3C   8   8   LDA #$06
29:BC3E   8   8   STA $01           ; All three enter mode six directly.
29:BC40   8   8   STZ $02           ; Reset action. The local substep byte remains eight here.
29:BC42   8   8   RTS
```

### 29:BC43

Incomplete parts.

```asm
; Source    M   X   Instruction       Interpretation
29:BC43   8   8   LDA #$0A
29:BC45   8   8   STA $03           ; Select the dialogue wait.
29:BC47   8   8   RTS
```

### 29:BC48

Introduction wait.

```asm
; Source    M   X   Instruction       Interpretation
29:BC48   8   8   LDA $1F3F
29:BC4B   8   8   BMI $29:BC55      ; Bit seven keeps waiting.
29:BC4D   8   8   LDA #$0C
29:BC4F   8   8   STA $03
29:BC51   8   8   LDA #$64
29:BC53   8   8   STA $33           ; On clear, start 100.
29:BC55   8   8   JSR $C7A7         ; Advance while waiting and on the release visit.
29:BC58   8   8   RTS
```

### 29:BC59

Countdown before the resource phase.

```asm
; Source    M   X   Instruction       Interpretation
29:BC59   8   8   DEC $33
29:BC5B   8   8   BNE $29:BC78      ; A nonzero countdown skips the shadow reset.
29:BC5D   8   8   STZ $00CB
29:BC60   8   8   STZ $00CC
29:BC63   8   8   STZ $00CD
29:BC66   8   8   LDA #$13
29:BC68   8   8   STA $00C1
29:BC6B   8   8   STZ $00C2
29:BC6E   8   8   STZ $00C9
29:BC71   8   8   STZ $00CA
29:BC74   8   8   LDA #$0E
29:BC76   8   8   STA $03           ; At zero enter step $0E.
29:BC78   8   8   JSR $C7A7         ; Advance even at expiry.
29:BC7B   8   8   RTS
```

### 29:BCCF

Completion of HP fill with the incomplete set.

```asm
; Source    M   X   Instruction       Interpretation
29:BCCF   8   8   LDA #$02
29:BCD1   8   8   STA $01           ; Enter combat.
29:BCD3   8   8   STZ $02
29:BCD5   8   8   STZ $03
29:BCD7   8   8   JSL $08DD02       ; Release the preceding gate.
29:BCDB   8   8   LDA #$09
29:BCDD   8   8   JSL $08C690       ; Select nine without a wrapper call.
29:BCE1   8   8   JSL $00D859       ; Submit the current pose.
29:BCE5   8   8   RTS
```

### 29:BCEE

Combat dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
29:BCEE   8   8   LDX $02
29:BCF0   8   8   JSR ($BD7F,X)     ; Run an action before the contact passes.
29:BCF3   8   8   JSL $08D752       ; Test player contact afterward.
```

### 29:BD3A

Nonzero weapon result without V.

```asm
; Source    M   X   Instruction       Interpretation
29:BD3A   8   8   BEQ $29:BD4A
29:BD3C   8   8   INC $3A           ; Mark a hit before testing HP.
29:BD3E   8   8   LDA $27
29:BD40   8   8   AND #$7F
29:BD42   8   8   CMP #$02
29:BD44   8   8   BMI $29:BD52      ; After masking, only zero or one takes the low-HP path.
```

### 29:BD5B

Low-HP scene transition.

```asm
; Source    M   X   Instruction       Interpretation
29:BD5B   8   8   LDA #$01
29:BD5D   8   8   STA $27           ; Set HP to one.
29:BD5F   8   8   STA $1F1D
29:BD62   8   8   JSL $08DC3C       ; Clear the shared capture state.
29:BD66   8   8   LDA #$00
29:BD68   8   8   STA $7FCD90
29:BD6C   8   8   LDA #$08
29:BD6E   8   8   STA $01           ; Enter mode eight at action zero.
29:BD70   8   8   STZ $02
29:BD72   8   8   STZ $03
29:BD74   8   8   LDA #$0C
29:BD76   8   8   JSL $08C690       ; Select script $0C without advancing.
29:BD7A   8   8   JSL $00D859       ; Submit once.
29:BD7E   8   8   RTS
```

### 29:BD8B

Combat choice.

```asm
; Source    M   X   Instruction       Interpretation
29:BD8B   8   8   LDX $03
29:BD8D   8   8   JMP ($BD90,X)     ; Index by the action or substep byte, without doubling.
```

### 29:BE17

End of combat choice.

```asm
; Source    M   X   Instruction       Interpretation
29:BE17   8   8   LDA $09FF
29:BE1A   8   8   AND #$7F
29:BE1C   8   8   BNE $29:BE24      ; Zero masked player HP cancels the chosen offsets.
29:BE1E   8   8   LDA #$00
29:BE20   8   8   STA $02
29:BE22   8   8   STZ $03
29:BE24   8   8   JSR $C7A7         ; Advance even after cancellation.
29:BE27   8   8   RTS
```

### 29:BE28

Single request.

```asm
; Source    M   X   Instruction       Interpretation
29:BE28   8   8   LDX $03
29:BE2A   8   8   JMP ($BE2D,X)     ; Index by the action or substep byte, without doubling.
```

### 29:BE33

Action two setup joins its first marker test immediately.

```asm
; Source    M   X   Instruction       Interpretation
29:BE33   8   8   LDA #$02
29:BE35   8   8   STA $03
29:BE37   8   8   LDA #$02
29:BE39   8   8   JSL $08C690       ; Install script two, starting with 12.
29:BE3D   8   8   JSL $08F625       ; Check facing before the marker.
29:BE41   8   8   BCS $29:BE49
29:BE43   8   8   LDA $11
29:BE45   8   8   EOR #$40
29:BE47   8   8   STA $11
29:BE49   8   8   BIT $0F
29:BE4B   8   8   BVC $29:BE6D      ; Bit six clear skips the request.
29:BE4D   8   8   STZ $0000         ; Subtype zero.
29:BE50   8   8   REP #$20
29:BE52  16   8   LDA #$FFE5
29:BE55  16   8   STA $0002
29:BE58  16   8   LDA #$FFFE
29:BE5B  16   8   STA $0004
29:BE5E  16   8   SEP #$20
29:BE60   8   8   LDA $11
29:BE62   8   8   STA $0006
29:BE65   8   8   JSL $29C5C9       ; Request the projectile before advancing.
29:BE69   8   8   LDA #$04
29:BE6B   8   8   STA $03           ; Enter the terminal wait regardless of pool result.
29:BE6D   8   8   JSR $C7A7         ; An advance on visit 12 publishes the flag for visit 13.
29:BE70   8   8   RTS
```

### 29:BE71

Action two terminal test.

```asm
; Source    M   X   Instruction       Interpretation
29:BE71   8   8   BIT $0F
29:BE73   8   8   BPL $29:BE6D      ; Nonnegative keeps advancing at the previous join.
29:BE75   8   8   STZ $02
29:BE77   8   8   STZ $03
29:BE79   8   8   JSR $C7A7         ; At the terminal flag reset both action bytes and advance once more.
29:BE7C   8   8   RTS
```

### 29:BE7D

Combat triple request.

```asm
; Source    M   X   Instruction       Interpretation
29:BE7D   8   8   LDX $03
29:BE7F   8   8   JMP ($BE82,X)     ; Index by the action or substep byte, without doubling.
```

### 29:BE8C

Action four setup.

```asm
; Source    M   X   Instruction       Interpretation
29:BE8C   8   8   LDA #$02
29:BE8E   8   8   STA $03
29:BE90   8   8   LDA #$03
29:BE92   8   8   JSL $08C690       ; Select script three with an initial count of six.
29:BE96   8   8   JSL $08F625       ; Check facing and continue directly into the first marker gate.
29:BE9A   8   8   BCS $29:BEA2
29:BE9C   8   8   LDA $11
29:BE9E   8   8   EOR #$40
29:BEA0   8   8   STA $11
```

### 29:BEA2

First combat request on visit 13, subtype two.

```asm
; Source    M   X   Instruction       Interpretation
29:BEA2   8   8   BIT $0F           ; Read bit six before advancing.
29:BEA4   8   8   BVC $29:BEAD
29:BEA6   8   8   JSR $C673         ; Attempt the subtype through the same producer on both routes.
29:BEA9   8   8   LDA #$04
29:BEAB   8   8   STA $03
29:BEAD   8   8   JSR $C7A7         ; Advance on both the waiting and requesting visits.
29:BEB0   8   8   RTS
```

### 29:BEB1

Second combat request on visit 40, subtype two.

```asm
; Source    M   X   Instruction       Interpretation
29:BEB1   8   8   BIT $0F           ; Read bit six before advancing.
29:BEB3   8   8   BVC $29:BEBC
29:BEB5   8   8   JSR $C693         ; Attempt the subtype through the same producer on both routes.
29:BEB8   8   8   LDA #$06
29:BEBA   8   8   STA $03
29:BEBC   8   8   JSR $C7A7         ; Advance on both the waiting and requesting visits.
29:BEBF   8   8   RTS
```

### 29:BEC0

Third combat request on visit 60, subtype four.

```asm
; Source    M   X   Instruction       Interpretation
29:BEC0   8   8   BIT $0F           ; Read bit six before advancing.
29:BEC2   8   8   BVC $29:BECB
29:BEC4   8   8   JSR $C6B6         ; Attempt the subtype through the same producer on both routes.
29:BEC7   8   8   LDA #$08
29:BEC9   8   8   STA $03
29:BECB   8   8   JSR $C7A7         ; Advance on both the waiting and requesting visits.
29:BECE   8   8   RTS
```

### 29:C26B

First scene request on visit 14, subtype two.

```asm
; Source    M   X   Instruction       Interpretation
29:C26B   8   8   BIT $0F           ; Read bit six before advancing.
29:C26D   8   8   BVC $29:C276
29:C26F   8   8   JSR $C673         ; Attempt the subtype through the same producer on both routes.
29:C272   8   8   LDA #$04
29:C274   8   8   STA $03
29:C276   8   8   JSR $C7A7         ; Advance on both the waiting and requesting visits.
29:C279   8   8   RTS
```

### 29:C27A

Second scene request on visit 41, subtype two.

```asm
; Source    M   X   Instruction       Interpretation
29:C27A   8   8   BIT $0F           ; Read bit six before advancing.
29:C27C   8   8   BVC $29:C285
29:C27E   8   8   JSR $C693         ; Attempt the subtype through the same producer on both routes.
29:C281   8   8   LDA #$06
29:C283   8   8   STA $03
29:C285   8   8   JSR $C7A7         ; Advance on both the waiting and requesting visits.
29:C288   8   8   RTS
```

### 29:C289

Third scene request on visit 61, subtype four.

```asm
; Source    M   X   Instruction       Interpretation
29:C289   8   8   BIT $0F           ; Read bit six before advancing.
29:C28B   8   8   BVC $29:C29E
29:C28D   8   8   JSR $C6B6         ; Attempt the subtype through the same producer on both routes.
29:C290   8   8   LDA #$08
29:C292   8   8   STA $03
29:C294   8   8   LDA #$3C
29:C296   8   8   STA $33           ; Set a 60-visit countdown.
29:C298   8   8   LDA #$0E
29:C29A   8   8   STA $02           ; Enter the next action immediately.
29:C29C   8   8   STZ $03           ; Overwrite the just-written step eight with zero.
29:C29E   8   8   JSR $C7A7         ; Advance on both the waiting and requesting visits.
29:C2A1   8   8   RTS
```

### 29:BECF

Combat only.

```asm
; Source    M   X   Instruction       Interpretation
29:BECF   8   8   BIT $0F
29:BED1   8   8   BPL $29:BED7      ; Keep stepping until the live flags turn negative.
29:BED3   8   8   STZ $02
29:BED5   8   8   STZ $03
29:BED7   8   8   JSR $C7A7         ; Advance even after returning to action zero.
29:BEDA   8   8   RTS
```

### 29:BEDB

Combat action six.

```asm
; Source    M   X   Instruction       Interpretation
29:BEDB   8   8   LDX $03
29:BEDD   8   8   JMP ($BEE0,X)     ; Index by the action or substep byte, without doubling.
```

### 29:BFA8

Combat action eight.

```asm
; Source    M   X   Instruction       Interpretation
29:BFA8   8   8   LDX $03
29:BFAA   8   8   JMP ($BFAD,X)     ; Index by the action or substep byte, without doubling.
```

### 29:BEE6

Shared entry.

```asm
; Source    M   X   Instruction       Interpretation
29:BEE6   8   8   LDA #$02
29:BEE8   8   8   STA $03
29:BEEA   8   8   LDA #$04
29:BEEC   8   8   JSL $08C690       ; Select script four before entering the common gate.
29:BEF0   8   8   LDA #$01
29:BEF2   8   8   STA $7FCD90
```

### 29:BF1C

Two flag tests, bit six first.

```asm
; Source    M   X   Instruction       Interpretation
29:BF1C   8   8   BIT $0F
29:BF1E   8   8   BVS $29:BF39      ; Issue follower requests on bit six.
29:BF20   8   8   BPL $29:BF35      ; A nonnegative flag without bit six only advances.
29:BF22   8   8   REP #$20
29:BF24  16   8   LDA #$DC89
29:BF27  16   8   STA $20
29:BF29  16   8   SEP #$20
29:BF2B   8   8   LDA #$04
29:BF2D   8   8   STA $03
29:BF2F   8   8   LDA #$05
29:BF31   8   8   JSL $08C690       ; A negative flag switches to script five.
29:BF35   8   8   JSR $C7A7         ; Advance even on the selection visit.
29:BF38   8   8   RTS
```

### 29:BF39

Follower branch.

```asm
; Source    M   X   Instruction       Interpretation
29:BF39   8   8   JSR $C631         ; Build two small linked records, then return to the advance.
29:BF3C   8   8   BRA $29:BF35
```

### 29:BFA0

Action six after terrain.

```asm
; Source    M   X   Instruction       Interpretation
29:BFA0   8   8   STZ $02
29:BFA2   8   8   STZ $03
29:BFA4   8   8   JSR $C7A7         ; The no-contact branch skips the two clears and still advances.
29:BFA7   8   8   RTS
```

### 29:BFDE

Action eight after proximity or terrain.

```asm
; Source    M   X   Instruction       Interpretation
29:BFDE   8   8   LDA #$06
29:BFE0   8   8   STA $03
29:BFE2   8   8   LDA #$08
29:BFE4   8   8   JSL $08C690       ; Select script eight on transition to step six.
29:BFE8   8   8   JSR $C7A7         ; Advance at that transition and on ordinary motion.
29:BFEB   8   8   RTS
```

### 29:BFEC

Step six.

```asm
; Source    M   X   Instruction       Interpretation
29:BFEC   8   8   BIT $0F
29:BFEE   8   8   BVC $29:C034      ; No bit six jumps directly to the tick.
29:BFF0   8   8   LDA #$01
29:BFF2   8   8   STA $33           ; Prime a one-visit timer for the sequence in x2-pool-fa37-2e.
29:BFF4   8   8   STZ $36
```

### 29:C030

Final join of step six.

```asm
; Source    M   X   Instruction       Interpretation
29:C030   8   8   JSL $29C60D       ; Request the small companion on the first eligible pass.
29:C034   8   8   JSR $C7A7         ; Advance independently of allocation.
29:C037   8   8   RTS
```

### 29:C089

Fourth pair count and common tick.

```asm
; Source    M   X   Instruction       Interpretation
29:C089   8   8   LDA #$0A
29:C08B   8   8   STA $03
29:C08D   8   8   LDA #$1E
29:C08F   8   8   STA $33           ; Initialize a delay of 30.
29:C091   8   8   JSR $C7A7         ; Advance on all pair and delay branches.
29:C094   8   8   RTS
```

### 29:C095

Remaining delay.

```asm
; Source    M   X   Instruction       Interpretation
29:C095   8   8   DEC $33
29:C097   8   8   BNE $29:C09D      ; Skip the clears until zero.
29:C099   8   8   STZ $02
29:C09B   8   8   STZ $03
29:C09D   8   8   JSR $C7A7         ; Tick even at expiry.
29:C0A0   8   8   RTS
```

### 29:C0A1

Combat action $0A.

```asm
; Source    M   X   Instruction       Interpretation
29:C0A1   8   8   LDX $03
29:C0A3   8   8   JMP ($C0A6,X)     ; Index by the action or substep byte, without doubling.
```

### 29:C0AA

Hit-sensitive wait.

```asm
; Source    M   X   Instruction       Interpretation
29:C0AA   8   8   LDA #$02
29:C0AC   8   8   STA $03
29:C0AE   8   8   LDA #$0C
29:C0B0   8   8   JSL $08C690       ; Select script $0C.
29:C0B4   8   8   LDA #$00
29:C0B6   8   8   STA $7FCD90
29:C0BA   8   8   LDA #$20
29:C0BC   8   8   STA $33           ; Initialize 32 before the first decrement.
29:C0BE   8   8   LDA $3A
29:C0C0   8   8   BNE $29:C0C6      ; A hit bypasses the timer and resets the action.
29:C0C2   8   8   DEC $33
29:C0C4   8   8   BNE $29:C0CA
29:C0C6   8   8   STZ $02
29:C0C8   8   8   STZ $03
29:C0CA   8   8   JSR $C7A7         ; Advance in either case.
29:C0CD   8   8   RTS
```

### 29:C0CF

Mode six scene.

```asm
; Source    M   X   Instruction       Interpretation
29:C0CF   8   8   LDA #$7F
29:C0D1   8   8   STA $1F4F
29:C0D4   8   8   LDX $02
29:C0D6   8   8   JSR ($C0DE,X)     ; Run the selected action.
29:C0D9   8   8   JSL $00D859       ; Submit independently of whether it advanced.
29:C0DD   8   8   RTS
```

### 29:C3E7

Mode eight scene.

```asm
; Source    M   X   Instruction       Interpretation
29:C3E7   8   8   LDA #$7F          ; A remains $7F through the dispatch, including on entry to $C4D0.
29:C3E9   8   8   STA $1F4F
29:C3EC   8   8   LDX $02
29:C3EE   8   8   JSR ($C3FF,X)     ; The upper six destinations repeat at different offsets from the mode-six table.
29:C3F1   8   8   LDA $02
29:C3F3   8   8   CMP #$12
29:C3F5   8   8   BMI $29:C3FA
29:C3F7   8   8   JSR $C740         ; Later actions can request a small effect.
29:C3FA   8   8   JSL $00D859       ; Submit independently of advancement.
29:C3FE   8   8   RTS
```

### 29:C0FC

Mode six setup.

```asm
; Source    M   X   Instruction       Interpretation
29:C0FC   8   8   LDA $1F3F
29:C0FF   8   8   BMI $29:C147      ; While dialogue is busy go directly to the tick.
29:C101   8   8   LDA #$02
29:C103   8   8   STA $02
29:C105   8   8   LDA #$0C
29:C107   8   8   JSL $08C690       ; After release install script $0C.
```

### 29:C143

Mode six setup tail.

```asm
; Source    M   X   Instruction       Interpretation
29:C143   8   8   LDA #$14
29:C145   8   8   STA $33           ; Start a 20-visit delay on release.
29:C147   8   8   JSR $C7A7         ; Shared tick on waiting and release paths.
29:C14A   8   8   RTS
```

### 29:C249

Mode six triple request.

```asm
; Source    M   X   Instruction       Interpretation
29:C249   8   8   LDX $03
29:C24B   8   8   JMP ($C24E,X)     ; Index by the action or substep byte, without doubling.
```

### 29:C256

Mode six action $0C entry.

```asm
; Source    M   X   Instruction       Interpretation
29:C256   8   8   LDA $1F3F
29:C259   8   8   BMI $29:C267      ; Busy dialogue advances a different script through the synchronizer.
29:C25B   8   8   LDA #$02
29:C25D   8   8   STA $03
29:C25F   8   8   LDA #$03
29:C261   8   8   JSL $08C690       ; When clear, select script three.
29:C265   8   8   BRA $29:C26A      ; Skip the tick this time. This shifts all three requests by one visit.
```

### 29:C267

Dialogue wait.

```asm
; Source    M   X   Instruction       Interpretation
29:C267   8   8   JSR $C6D6         ; Use the first edge-sensitive synchronizer.
29:C26A   8   8   RTS
```

### 29:C2A2

Mode six action $0E.

```asm
; Source    M   X   Instruction       Interpretation
29:C2A2   8   8   DEC $33
29:C2A4   8   8   BNE $29:C2BC      ; Keep advancing for 60 countdown visits.
29:C2A6   8   8   LDA #$40
29:C2A8   8   8   TRB $11
29:C2AA   8   8   LDA #$10
29:C2AC   8   8   STA $02
29:C2AE   8   8   STZ $00CB
29:C2B1   8   8   STZ $00CC
29:C2B4   8   8   STZ $00CD
29:C2B7   8   8   LDA #$33
29:C2B9   8   8   JSR $C7AC         ; Request dialogue $33 on the last.
29:C2BC   8   8   JSR $C7A7         ; Tick even on the request visit.
29:C2BF   8   8   RTS
```

### 29:C321

Scene action $16 or $18 depending on mode.

```asm
; Source    M   X   Instruction       Interpretation
29:C321   8   8   BIT $0F
29:C323   8   8   BVC $29:C354      ; Wait for bit six and still advance.
```

### 29:C34C

Scene marker consumed.

```asm
; Source    M   X   Instruction       Interpretation
29:C34C   8   8   INC $02
29:C34E   8   8   INC $02
29:C350   8   8   LDA #$3C
29:C352   8   8   STA $33           ; Start 60 before advancing.
29:C354   8   8   JSR $C7A7         ; Shared tick.
29:C357   8   8   RTS
```

### 29:C358

Next action.

```asm
; Source    M   X   Instruction       Interpretation
29:C358   8   8   DEC $33
29:C35A   8   8   BPL $29:C37B      ; Zero still waits. The negative result on visit 61 releases.
```

### 29:C39C

Common tail after that signed test.

```asm
; Source    M   X   Instruction       Interpretation
29:C39C   8   8   JSL $08E10B       ; Submit the effect request.
29:C3A0   8   8   JSR $C7A7         ; Then advance.
29:C3A3   8   8   RTS
```

### 29:C440

Mode eight action four.

```asm
; Source    M   X   Instruction       Interpretation
29:C440   8   8   LDA $0A03
29:C443   8   8   AND #$04
29:C445   8   8   BEQ $29:C48A      ; A missing player contact bit still ticks.
```

### 29:C476

Mode eight action four, stationary choice.

```asm
; Source    M   X   Instruction       Interpretation
29:C476  16   8   SEP #$20
29:C478   8   8   LDA #$40
29:C47A   8   8   TRB $11
29:C47C   8   8   LDA #$08
29:C47E   8   8   STA $02
29:C480   8   8   LDA #$09
29:C482   8   8   JSL $08C690       ; Select script nine.
29:C486   8   8   LDA #$1E
29:C488   8   8   STA $33           ; Initialize 30.
29:C48A   8   8   JSR $C7A7         ; Advance on wait and both transition branches.
29:C48D   8   8   RTS
```

### 29:C4B8

Mode eight action eight.

```asm
; Source    M   X   Instruction       Interpretation
29:C4B8   8   8   DEC $33
29:C4BA   8   8   BNE $29:C4CF
29:C4BC   8   8   INC $33           ; Restore one after expiry so a mismatch retries each visit.
29:C4BE   8   8   LDA $09DB
29:C4C1   8   8   CMP #$08          ; Require player byte eight.
29:C4C3   8   8   BNE $29:C4CF
29:C4C5   8   8   LDA #$0A
29:C4C7   8   8   STA $02
29:C4C9   8   8   LDA #$04
29:C4CB   8   8   JSL $08C690       ; Select script four without advancing.
29:C4CF   8   8   RTS
```

### 29:C4D0

Mode eight action $0A, no wrapper call.

```asm
; Source    M   X   Instruction       Interpretation
29:C4D0   8   8   BIT $0F           ; A=$7F from the dispatcher. The following branch uses Z, ignoring flag bit seven.
29:C4D2   8   8   BNE $29:C4F4      ; Any low bit set holds the action without an advance.
29:C4D4   8   8   LDA #$0C
29:C4D6   8   8   STA $02
29:C4D8   8   8   LDA #$06
29:C4DA   8   8   JSL $08C690       ; Ordinary initial flags zero replace the unadvanced script four with six.
29:C4DE   8   8   REP #$20
29:C4E0  16   8   LDA #$FA80
29:C4E3  16   8   STA $1A
29:C4E5  16   8   SEP #$20
29:C4E7   8   8   LDA #$40
29:C4E9   8   8   TRB $11
29:C4EB   8   8   JSR $C631         ; Set up followers without waiting for the script-four marker.
29:C4EE   8   8   LDA #$01
29:C4F0   8   8   STA $7FCD90
29:C4F4   8   8   RTS
```

### 29:C519

Mode eight action $0E.

```asm
; Source    M   X   Instruction       Interpretation
29:C519   8   8   BIT $0F
29:C51B   8   8   BPL $29:C52B      ; Wait until the flag byte is negative. Test before advancing.
29:C51D   8   8   LDA #$10
29:C51F   8   8   STA $02
29:C521   8   8   LDA #$28
29:C523   8   8   STA $33           ; A negative result initializes 40.
29:C525   8   8   STZ $1F1F
29:C528   8   8   STZ $1F20
29:C52B   8   8   JSR $C7A7         ; Tick even on transition.
29:C52E   8   8   RTS
```

### 29:C52F

Action $10.

```asm
; Source    M   X   Instruction       Interpretation
29:C52F   8   8   DEC $33
29:C531   8   8   BNE $29:C542      ; Wait for post-decrement zero.
29:C533   8   8   LDA #$12
29:C535   8   8   STA $02
29:C537   8   8   LDA #$5B
29:C539   8   8   JSL $00851E       ; Submit command $5B.
29:C53D   8   8   LDA #$34
29:C53F   8   8   JSR $C7AC         ; Request dialogue $34.
29:C542   8   8   JSR $C7A7         ; Tick on both paths.
29:C545   8   8   RTS
```

### 29:C56D

Busy branch of the following action.

```asm
; Source    M   X   Instruction       Interpretation
29:C56D   8   8   JSR $C70B         ; Use the second synchronizer.
29:C570   8   8   RTS
```

### 29:C6D6

Mode six synchronization.

```asm
; Source    M   X   Instruction       Interpretation
29:C6D6   8   8   LDA $1F51
29:C6D9   8   8   BEQ $29:C6E1      ; Zero permits the primary comparison.
29:C6DB   8   8   LDA $3E
29:C6DD   8   8   BEQ $29:C6F4      ; On the rising nonzero edge clear the primary before selecting zero.
29:C6DF   8   8   BRA $29:C6FD
```

### 29:C6E1

Mode six synchronization.

```asm
; Source    M   X   Instruction       Interpretation
29:C6E1   8   8   LDA $1F50
29:C6E4   8   8   CMP $3D
29:C6E6   8   8   BEQ $29:C6FD      ; An unchanged primary advances without selection.
29:C6E8   8   8   CMP #$01
29:C6EA   8   8   BNE $29:C6F7
29:C6EC   8   8   LDA #$01
29:C6EE   8   8   JSL $08C690       ; A change to one selects one.
29:C6F2   8   8   BRA $29:C6FD
```

### 29:C6F4

Mode six synchronization.

```asm
; Source    M   X   Instruction       Interpretation
29:C6F4   8   8   STZ $1F50         ; Only the secondary edge clears the global primary here.
29:C6F7   8   8   LDA #$00
29:C6F9   8   8   JSL $08C690       ; Otherwise select zero for a changed value other than one.
29:C6FD   8   8   JSR $C7A7         ; Always advance before caching the two bytes.
29:C700   8   8   LDA $1F50
29:C703   8   8   STA $3D
29:C705   8   8   LDA $1F51
29:C708   8   8   STA $3E           ; Save the secondary for the next edge test.
29:C70A   8   8   RTS
```

### 29:C70B

Mode eight synchronization.

```asm
; Source    M   X   Instruction       Interpretation
29:C70B   8   8   LDA $1F51
29:C70E   8   8   BEQ $29:C716
29:C710   8   8   LDA $3E           ; A nonzero secondary consults the saved one.
29:C712   8   8   BEQ $29:C729      ; Its rising edge selects $0A.
29:C714   8   8   BRA $29:C732
```

### 29:C716

Mode eight synchronization.

```asm
; Source    M   X   Instruction       Interpretation
29:C716   8   8   LDA $1F50
29:C719   8   8   CMP $3D
29:C71B   8   8   BEQ $29:C732      ; Unchanged skips selection.
29:C71D   8   8   CMP #$01
29:C71F   8   8   BNE $29:C729
29:C721   8   8   LDA #$0B
29:C723   8   8   JSL $08C690       ; A change to one selects $0B.
29:C727   8   8   BRA $29:C732
```

### 29:C729

Mode eight synchronization.

```asm
; Source    M   X   Instruction       Interpretation
29:C729   8   8   LDA #$0A
29:C72B   8   8   JSL $08C690       ; Other changes or a secondary rising edge select $0A.
29:C72F   8   8   STZ $1F50         ; Here either case clears the global primary.
29:C732   8   8   JSR $C7A7         ; Advance even when the secondary remains nonzero.
29:C735   8   8   LDA $1F50
29:C738   8   8   STA $3D           ; Cache the possibly cleared primary.
29:C73A   8   8   LDA $1F51
29:C73D   8   8   STA $3E           ; Also cache the secondary.
29:C73F   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-pool-fa37-2e.md`
- `docs/parity/native-code/x2/x2-pool-f653-3f.md`
- `docs/parity/native-code/x2/x2-shared-2ac082.md`
- `docs/parity/native-code/x2/x2-shared-02e7b4.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/bosses/X2.md`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharpShared/Engine/Menus/X2PauseMenuRaster.cs`
- `XSharp.Tests/GameManagerTests.cs`
- `XSharpShared/Engine/Players/X2/NativeAnimation.cs`
- `XSharpShared/Engine/Players/X2/BusterAnimationData.cs`
- `tools/parity/test_x2_shared_services.py`

## Open questions

- Counting the script selection visit as one, the tests observe combat action two requesting subtype zero on visit 13 and leaving on 42. Action four requests 2,2,4 on visits 13,40,60 and leaves on 94. Mode six action $0C uses visits 14,41,61, assuming the dialogue has already cleared. With all eight projectile slots occupied, the requests fail and all these transitions still occur. The probes verify the local clocks, without other actors or hit interruptions.
- All eight part masks are checked at both reads, including a forced change between them. With eight qualifying floor visits and no intervening flight visits, the first seven contacts and their resets give fourteen advances. The eighth bypasses the wrapper. The second part test follows dialogue request $31. The source and lifetime of variant four and the natural sequence of floor contacts still require capture.
- CampaignContext.ZeroParts can represent the three inventory bits. X2PauseMenuRaster.Complete hides an incomplete set under an independent weapon gate, so its projected mask cannot reconstruct this encounter state. The native controller checks the full part bytes twice and takes the sign of their intersection. NativeAnimation.Advance models the byte countdown but its current Script switch and BusterAnimationData fallback have no sheet $3A binding. A generic tick per update would also advance on some visits that skip the wrapper.
- No complete fight, route or story outcome is asserted. The tests exercise all thirty JSR instructions and selected paths into them. Dialogue control bytes are supplied directly for the edge cases. The later use of the shared scene bytes by other actors depends on scheduling.

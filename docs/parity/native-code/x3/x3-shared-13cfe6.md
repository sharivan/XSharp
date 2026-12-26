# X3 — Press Disposer tether map calls and return timing

The four bank $13 calls use byte Y as a switch. One opens the tether with stage patch $10. Zero closes it with $0F after cancellation or the 60-call closing interval. Both paths target the same two columns and three rows on the second background layer. The service restores the flags saved after the selector addition. The callers rely on the map writes and do not test a result code. The stage $0A row at $05:E7BB gives $05:EEB6 for closure and $05:EEC6 for opening. Each starts descriptors at +1 and +8 and terminates at +15 decimal. At room (5632, 1536) the aligned background cells start locally at (208, 16), matching PressDisposer.SetTether. XSharp visits rows first, while the ROM visits columns first.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Tether direct page | +$01 | 1 | Primary state offset for the type-three component dispatcher. Teardown selects four. | `13:C5FD`, `13:CEB9` |
| Tether direct page | +$02 | 1 | Setup offset eight for subtype two. Active component offset four selects the tether. | `13:CD45`, `13:C60F`, `13:C739`, `13:C7C5` |
| Tether direct page | +$03 | 1 | Even phase selector, zero for hidden, two for opening, four for extension, six for retraction, eight for closing. | `13:CAD1`, `13:CB09`, `13:CB5A`, `13:CB90`, `13:CBB4`, `13:CBD7`, `13:CBF2` |
| Tether direct page | +$04 | 3 | X fraction followed by the 16-bit integer. Retraction tests only the low integer byte before clamping. | `02:D791`, `02:D795`, `02:D7A2`, `13:D06E`, `13:D07F` |
| Tether direct page | +$07 | 3 | Y fraction followed by the integer copied and adjusted for the owner motion. | `02:D7A7`, `02:D7AB`, `02:D7BE`, `13:D088`, `13:D179` |
| Tether direct page | +$0B | 1 | Component subtype. Two supplies the tether position index. This is not the patch selector. | `13:CD3E`, `13:CE54` |
| Tether direct page | +$0F | 1 | High bit gates opening completion and the next closing control. | `13:CB27`, `13:CBBF` |
| Tether direct page | +$1A | 2 | Horizontal 8.8 step. The tether complements it on reversal. | `13:D024`, `13:D029`, `02:D793` |
| Tether direct page | +$1C | 2 | Up-positive vertical 8.8 step, also complemented on reversal. | `13:D01D`, `13:D022`, `02:D7A9` |
| Tether direct page | +$30 | 1 | Set on initialization, cleared after the opening request and set on ordinary completion. Cancellation does not explicitly set it. | `13:C721`, `13:CB0B`, `13:CBDB` |
| Tether direct page | +$35 | 1 | Cleared on extension, set on successful player contact and checked while returning. | `13:CB5C`, `13:CB85`, `13:CB97` |
| Tether direct page | +$39 | 1 | Close delay of $3C decremented before checking zero. Request six bypasses the decrement. | `13:CBB0`, `13:CBC9` |
| Tether direct page | +$3B | 1 | Cycle count set to one on opening. A nonzero post-decrement result reopens phase two without changing the map. Teardown reuses it. | `13:CB0F`, `13:CBCD`, `13:CEC1` |
| Tether direct page | +$3E | 2 | Pointer to the owning actor. The tether checks its occupied and state bytes before the phase dispatch. | `13:CD4B`, `13:CAC1`, `13:CAC3`, `13:CAC8`, `13:D167` |
| ID $67 link | +$3E | 2 | For the separately allocated links this word points at the tether itself. | `13:D0C6` |
| WRAM bank $7F | $CD90 | 1 | Shared request. The nozzle posts one after cooldown. Six cancels only where explicitly tested. | `13:CA82`, `13:CAF6`, `13:CB1F`, `13:CB6C`, `13:CBB7`, `13:CBD3`, `13:CBFB` |
| Low WRAM | $002C | 2 | Absolute X origin, $0FD8 for tether, $0F90 for nozzle. The scroll-relative variant uses foreground X plus $18. | `13:CFEB`, `13:D007`, `13:CF74`, `02:C496` |
| Low WRAM | $002E | 2 | Absolute Y origin, $0518 for tether and $0538 for nozzle. Each run adds its own second displacement. | `13:CFF1`, `13:D00D`, `13:CF7E`, `02:C49F` |
| Low WRAM | $1FAE | 1 | Low stage index doubled before reading the relative directory offset. | `02:C426`, `02:C429`, `02:C42F` |
| Low WRAM | $1FE2 | 2 | Destination base $5000 or $5800, depending on layer. | `02:C43B`, `02:C454`, `02:C721` |
| Low WRAM | $1FE4 | 2 | Accepted cell count in the current run. Used only after the unconditional map store. | `02:C46A`, `02:C4E0`, `02:C4F6`, `02:C5E9` |
| Low WRAM | $1FE6 | 2 | First accepted cell latch, cleared per run. | `02:C467`, `02:C4F9`, `02:C4FE` |
| Low WRAM | $1FE8 | 2 | Control byte masked to bits 7 and 0 for follow-up processing. | `02:C48C`, `02:C48F` |
| Low WRAM | $1FEA | 2 | Coordinate offset zero advances X, two advances Y. Tether runs are vertical. | `02:C470`, `02:C480`, `02:C483`, `02:C4D0` |
| Low WRAM | $1FEE | 2 | Layer-specific source copied from $09C5 or $09C8. | `02:C43E`, `02:C441`, `02:C457`, `02:C45A` |
| Patch scratch, D = $0000 | $00 | 4 | Current run X and Y, two words. Each selected coordinate advances by $10 after the write. | `02:C498`, `02:C4A1`, `02:C4D3`, `02:C4D9` |
| Patch scratch, D = $0000 | $06 | 2 | Within-scene byte offset, 32 bytes per row and two per cell. | `04:BF4F`, `04:BF6E` |
| Patch scratch, D = $0000 | $08 | 2 | Stride value $20 or one. The low bit selects the vertical split calculation. | `02:C486`, `02:C55B` |
| Patch scratch, D = $0000 | $0A | 2 | Remaining cells in this run, initialized to three for each of the two tether columns. | `02:C488`, `02:C4DC` |
| Patch scratch, D = $0000 | $0C | 2 | First admitted destination or current fragment address. | `02:C724`, `02:C73C`, `02:C5F4` |
| Patch scratch, D = $0000 | $10 | 3 | Long scene directory address. Background resolves through $7E:EC00. | `04:BF26`, `04:BF2B`, `04:BF65` |
| Patch scratch, D = $0000 | $14 | 2 | Indirect scroll X pointer for the range calculation, selected by layer. | `02:C50C`, `02:C51A`, `02:C521` |
| Patch scratch, D = $0000 | $18 | 2 | Indirect scroll Y pointer. The second layer uses $1EA0. | `02:C511`, `02:C51F`, `02:C53E` |
| Patch scratch, D = $0000 | $1C | 2 | Source pointer for the first accepted cell of this run. | `02:C503`, `02:C636`, `02:C638` |
| Patch scratch, D = $0000 | $20 | 2 | Bank $05 program start. Y steps through seven-byte descriptors beginning at displacement one. | `02:C436`, `02:C447`, `02:C473`, `02:C4A8` |
| Patch scratch, D = $0000 | $24 | 2 | Cursor computed by adding a relative displacement to the program start. Advance two bytes per map write. | `02:C4AA`, `02:C4C2`, `02:C4CB`, `02:C4CD` |
| Patch scratch, D = $0000 | $28 | 2 | Map offset, zero for the foreground or $7E00 for the second layer. | `02:C460`, `02:C4AF`, `02:C4BF`, `02:C513` |
| WRAM bank $7E | $EC00 | 1024 | Scene table addressed as 32 rows by 32 columns. Both tether programs look up byte $AF within it. | `04:BF26`, `04:BF57`, `04:BF62`, `04:BF65` |
| WRAM bank $7E | $2800 + X | 2 | Map word selected by the computed scene displacement, layer and cell offset. Written regardless of the subsequent range check. | `02:C4BF`, `02:C4C4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `13:CFFE` | `11 C4 02` | encoded | `02:C411` | `13:CFFD` | Tether patch service, including the explicit bank byte. |
| `13:D017` | `11 C4 02` | encoded | `02:C411` | `13:D016` | Direct nozzle selector with a different origin. |
| `13:CF88` | `11 C4 02` | encoded | `02:C411` | `13:CF87` | Foreground scroll-relative selector. |
| `05:E7D3` | `94 EE` | `05` | `05:EE94` | `02:C433` | Stage $0A patch $0C for conveyor activation. The stage row starts at $05:E7BB. |
| `05:E7D5` | `9D EE` | `05` | `05:EE9D` | `02:C433` | Stage $0A patch $0D for conveyor restoration. The stage row starts at $05:E7BB. |
| `05:E7D7` | `A6 EE` | `05` | `05:EEA6` | `02:C433` | Stage $0A patch $0E for nozzle opening. The stage row starts at $05:E7BB. |
| `05:E7D9` | `B6 EE` | `05` | `05:EEB6` | `02:C433` | Stage $0A patch $0F for tether closure. The stage row starts at $05:E7BB. |
| `05:E7DB` | `C6 EE` | `05` | `05:EEC6` | `02:C433` | Stage $0A patch $10 for tether opening. The stage row starts at $05:E7BB. |
| `05:E7E1` | `E8 EE` | `05` | `05:EEE8` | `02:C433` | Stage $0A patch $13 for nozzle closure. The stage row starts at $05:E7BB. |
| `80:FAE3` | `C9 FC` | `80` | `80:FCC9` | `80:DD24` | Type 3 ID $5A, offset $B4 in the bank $80 table. |
| `80:FCCA` | `FD C5 13` | encoded | `13:C5FD` | `80:FCC9` | Press Disposer component controller. |
| `13:C603` | `0F C6` | `13` | `13:C60F` | `13:C5FF` | Setup state zero. |
| `13:C605` | `C5 C7` | `13` | `13:C7C5` | `13:C5FF` | Active state two. |
| `13:C61D` | `15 C7` | `13` | `13:C715` | `13:C611` | Component setup offset eight. |
| `13:C7CD` | `7B C9` | `13` | `13:C97B` | `13:C7C7` | Nozzle component offset two. |
| `13:C7CF` | `BF CA` | `13` | `13:CABF` | `13:C7C7` | Tether component offset four. |
| `13:CAEC` | `F6 CA` | `13` | `13:CAF6` | `13:CAD3` | Tether phase + $00 selects hidden. |
| `13:CAEE` | `1F CB` | `13` | `13:CB1F` | `13:CAD3` | Tether phase + $02 selects opening. |
| `13:CAF0` | `71 CB` | `13` | `13:CB71` | `13:CAD3` | Tether phase + $04 selects extension. |
| `13:CAF2` | `93 CB` | `13` | `13:CB93` | `13:CAD3` | Tether phase + $06 selects return. |
| `13:CAF4` | `B7 CB` | `13` | `13:CBB7` | `13:CAD3` | Tether phase + $08 selects closing. |
| `13:CB05` | `E6 CF` | `13` | `13:CFE6` | `13:CB04` | Short bank $13 call with Y = 1 for opening. |
| `13:CB68` | `E6 CF` | `13` | `13:CFE6` | `13:CB67` | Short bank $13 call with Y = 0 for opening cancellation. |
| `13:CBE0` | `E6 CF` | `13` | `13:CFE6` | `13:CBDF` | Short bank $13 call with Y = 0 for normal completion. |
| `13:CBF7` | `E6 CF` | `13` | `13:CFE6` | `13:CBF6` | Short bank $13 call with Y = 0 for closing cancellation. |
| `13:C9B9` | `C5 C9` | `13` | `13:C9C5` | `13:C996` | Nozzle phase + $00 selects idle. |
| `13:C9BB` | `00 CA` | `13` | `13:CA00` | `13:C996` | Nozzle phase + $02 selects outward travel. |
| `13:C9BD` | `25 CA` | `13` | `13:CA25` | `13:C996` | Nozzle phase + $04 selects inward travel. |
| `13:C9BF` | `35 CA` | `13` | `13:CA35` | `13:C996` | Nozzle phase + $06 selects between shots. |
| `13:C9C1` | `7C CA` | `13` | `13:CA7C` | `13:C996` | Nozzle phase + $08 selects cooldown. |
| `13:C9C3` | `89 CA` | `13` | `13:CA89` | `13:C996` | Nozzle phase + $0A selects destruction. |
| `02:C44C` | `EB C4` | `02` | `02:C4EB` | `02:C44B` | JMP to 02C4EB from 02C44B. |
| `02:C4B4` | `1B BF 04` | encoded | `04:BF1B` | `02:C4B3` | JSL to 04BF1B from 02C4B3. |
| `02:C4BA` | `1F BF 04` | encoded | `04:BF1F` | `02:C4B9` | The helper returns the cell byte offset in word A. |
| `02:C4C9` | `EF C4` | `02` | `02:C4EF` | `02:C4C8` | Count the cell for follow-up work only if accepted by the range test. |
| `02:C4E6` | `5A C5` | `02` | `02:C55A` | `02:C4E5` | JSR to 02C55A from 02C4E5. |
| `02:C4E9` | `67 C4` | `02` | `02:C467` | `02:C4E8` | Y still indexes the next seven-byte record. |
| `04:BF1C` | `2F BF` | `04` | `04:BF2F` | `04:BF1B` | Use the first scene table. |
| `04:BF20` | `23 BF` | `04` | `04:BF23` | `04:BF1F` | The tether path uses this alternate entry. |
| `13:C716` | `5C E1 02` | encoded | `02:E15C` | `13:C715` | JSL to 02E15C from 13C715. |
| `13:C71C` | `67 B9 04` | encoded | `04:B967` | `13:C71B` | Start control $15. |
| `13:C724` | `4E CE` | `13` | `13:CE4E` | `13:C723` | Run the common component setup. |
| `13:CAD7` | `65 D1` | `13` | `13:D165` | `13:CAD6` | Apply the owner displacement after the phase service. |
| `13:CADA` | `74 CB 04` | encoded | `04:CB74` | `13:CAD9` | JSL to 04CB74 from 13CAD9. |
| `13:CAE2` | `36 D6 02` | encoded | `02:D636` | `13:CAE1` | Refresh position submission. |
| `13:CAE9` | `B7 CE` | `13` | `13:CEB7` | `13:CAE8` | Schedule teardown through $CEB7. This exit contains no explicit closure request. |
| `13:CB14` | `67 B9 04` | encoded | `04:B967` | `13:CB13` | Initialize control two independently of any return value from the patch service. |
| `13:CB2E` | `67 B9 04` | encoded | `04:B967` | `13:CB2D` | Select a control by the byte in A. |
| `13:CB32` | `08 D3 04` | encoded | `04:D308` | `13:CB31` | Read the target direction before setting the velocity. |
| `13:CB3C` | `2E D0` | `13` | `13:D02E` | `13:CB3B` | JSR to 13D02E from 13CB3B. |
| `13:CB41` | `94 D0` | `13` | `13:D094` | `13:CB40` | Attempt four link allocations in the order three, zero, one, two. |
| `13:CB46` | `94 D0` | `13` | `13:D094` | `13:CB45` | JSR to 13D094 from 13CB45. |
| `13:CB4B` | `94 D0` | `13` | `13:D094` | `13:CB4A` | JSR to 13D094 from 13CB4A. |
| `13:CB50` | `94 D0` | `13` | `13:D094` | `13:CB4F` | JSR to 13D094 from 13CB4F. |
| `13:CB55` | `2B 80 01` | encoded | `01:802B` | `13:CB54` | Issue the control request after all attempts. |
| `13:CB5F` | `4A B9 04` | encoded | `04:B94A` | `13:CB5E` | Advance the current control. |
| `13:CB72` | `8E D7 02` | encoded | `02:D78E` | `13:CB71` | Integrate the two velocity words. |
| `13:CB76` | `F7 C0 04` | encoded | `04:C0F7` | `13:CB75` | Resolve terrain flags. |
| `13:CB7E` | `31 CB 04` | encoded | `04:CB31` | `13:CB7D` | Test current contact eligibility. |
| `13:CB88` | `34 D0 04` | encoded | `04:D034` | `13:CB87` | Set the hold state before reversal on the player path. |
| `13:CB8C` | `1B D0` | `13` | `13:D01B` | `13:CB8B` | Complement both velocity words. There is no +1 in this helper. |
| `13:CB94` | `8E D7 02` | encoded | `02:D78E` | `13:CB93` | Integrate the two velocity words. |
| `13:CB9C` | `42 D0` | `13` | `13:D042` | `13:CB9B` | JSR to 13D042 from 13CB9B. |
| `13:CBA1` | `5D D0` | `13` | `13:D05D` | `13:CBA0` | JSR to 13D05D from 13CBA0. |
| `13:CBA4` | `6C D0` | `13` | `13:D06C` | `13:CBA3` | JSR to 13D06C from 13CBA3. |
| `13:CBAB` | `67 B9 04` | encoded | `04:B967` | `13:CBAA` | Select a control by the byte in A. |
| `13:CBC6` | `67 B9 04` | encoded | `04:B967` | `13:CBC5` | Select a control by the byte in A. |
| `13:CBE3` | `4A B9 04` | encoded | `04:B94A` | `13:CBE2` | Advance the control on the normal completion path. |
| `13:CBEA` | `67 B9 04` | encoded | `04:B967` | `13:CBE9` | Select a control by the byte in A. |
| `13:D097` | `A7 D8 02` | encoded | `02:D8A7` | `13:D096` | The result uses Z with word X. |
| `13:D0B7` | `CE D0` | `13` | `13:D0CE` | `13:D0B6` | Select a velocity based on the supplied link index. |
| `02:C4F0` | `09 C5` | `02` | `02:C509` | `02:C4EF` | JSR to 02C509 from 02C4EF. |
| `02:C506` | `19 C7` | `02` | `02:C719` | `02:C505` | Compute follow-up destination using the current cell. |
| `02:C561` | `84 C5` | `02` | `02:C584` | `02:C560` | JSR to 02C584 from 02C560. |
| `02:C568` | `E9 C5` | `02` | `02:C5E9` | `02:C567` | JSR to 02C5E9 from 02C567. |
| `02:C56D` | `43 C6` | `02` | `02:C643` | `02:C56C` | If split, process the wrapped fragment first. |
| `02:C580` | `43 C6` | `02` | `02:C643` | `02:C57F` | Process the remaining segment and restore Y. Transfer contents are outside this trace. |
| `13:C6D3` | `6B CF` | `13` | `13:CF6B` | `13:C6D2` | Pass $0C to the scroll-relative variant. |
| `13:C974` | `6B CF` | `13` | `13:CF6B` | `13:C973` | Pass $0D to the conveyor helper. |
| `13:CCC8` | `6B CF` | `13` | `13:CF6B` | `13:CCC7` | Also selects $0D with no added selector bias. |
| `13:C980` | `65 D1` | `13` | `13:D165` | `13:C97F` | Update vertical position from the owner. |
| `13:C99A` | `36 D6 02` | encoded | `02:D636` | `13:C999` | Refresh position submission. |
| `13:C99E` | `74 CB 04` | encoded | `04:CB74` | `13:C99D` | JSL to 04CB74 from 13C99D. |
| `13:C9AD` | `B7 CE` | `13` | `13:CEB7` | `13:C9AC` | Use the shared teardown. |
| `13:C9D8` | `97 D1` | `13` | `13:D197` | `13:C9D7` | Attempt the three associated parts. |
| `13:C9DD` | `97 D1` | `13` | `13:D197` | `13:C9DC` | JSR to 13D197 from 13C9DC. |
| `13:C9E2` | `97 D1` | `13` | `13:D197` | `13:C9E1` | JSR to 13D197 from 13C9E1. |
| `13:C9FD` | `02 D0` | `13` | `13:D002` | `13:C9FC` | Y = $0E goes unchanged to $13:D002. |
| `13:CA01` | `8E D7 02` | encoded | `02:D78E` | `13:CA00` | Integrate the two velocity words. |
| `13:CA26` | `8E D7 02` | encoded | `02:D78E` | `13:CA25` | Integrate the two velocity words. |
| `13:CA2E` | `D0 CD` | `13` | `13:CDD0` | `13:CA2D` | JSR to 13CDD0 from 13CA2D. |
| `13:CA63` | `02 D0` | `13` | `13:D002` | `13:CA62` | Raw Y = $13 selects the closed nozzle program. |
| `13:CA71` | `02 D0` | `13` | `13:D002` | `13:CA70` | The same $13 request precedes the 60-call delay. |
| `13:CA96` | `02 D0` | `13` | `13:D002` | `13:CA95` | Y = $0E uses the same origin as the earlier opening request. |
| `13:CA99` | `7E D1` | `13` | `13:D17E` | `13:CA98` | JSR to 13D17E from 13CA98. |
| `13:CA9C` | `B7 CE` | `13` | `13:CEB7` | `13:CA9B` | JSR to 13CEB7 from 13CA9B. |
| `13:C64E` | `2D CD` | `13` | `13:CD2D` | `13:C64D` | The helper builds another $5A record. This call precedes the independent creation of links. |
| `13:CD2E` | `A7 D8 02` | encoded | `02:D8A7` | `13:CD2D` | The type-three allocator returns word X. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 13:CFE6

Fixed tether patch wrapper.

```asm
; Source    M   X   Instruction       Interpretation
13:CFE6   8   8   REP #$20          ; All four bank $13 JSR sites have byte A and indexes. Widen only A. Absolute accesses address low WRAM, independent of the actor direct page.
```

### 13:CFE8

Install two absolute coordinate words.

```asm
; Source    M   X   Instruction       Interpretation
13:CFE8  16   8   LDA #$0FD8
13:CFEB  16   8   STA $002C         ; Set absolute scratch X to $0FD8. D still points at the tether, so this is not its +$2C field.
13:CFEE  16   8   LDA #$0518
13:CFF1  16   8   STA $002E         ; Set Y to $0518. The following mask clears the accumulator high byte before SEP.
13:CFF4  16   8   AND #$00FF
13:CFF7  16   8   SEP #$20
```

### 13:CFF9

Form the patch number and call the preserving service.

```asm
; Source    M   X   Instruction       Interpretation
13:CFF9   8   8   TYA               ; Take Y as a byte. The caller supplies zero or one.
13:CFFA   8   8   CLC
13:CFFB   8   8   ADC #$0F          ; With carry cleared, add $0F. Both observed binary sums have C, V, N and Z clear.
13:CFFD   8   8   JSL $02C411       ; JSL encodes bank $02. The callee saves this arithmetic status, D and DB. A, X and Y are scratch.
13:D001   8   8   RTS               ; RTS returns to the near caller. No caller tests a patch success flag.
```

### 13:D002

Adjacent nozzle wrapper.

```asm
; Source    M   X   Instruction       Interpretation
13:D002   8   8   REP #$20          ; A separate entry in the same bank also takes byte Y.
```

### 13:D004

Set the nozzle origin.

```asm
; Source    M   X   Instruction       Interpretation
13:D004  16   8   LDA #$0F90
13:D007  16   8   STA $002C         ; Use $0F90 instead of the tether X.
13:D00A  16   8   LDA #$0538
13:D00D  16   8   STA $002E         ; Use $0538 for the second word.
13:D010  16   8   AND #$00FF
13:D013  16   8   SEP #$20
```

### 13:D015

Send the raw selector.

```asm
; Source    M   X   Instruction       Interpretation
13:D015   8   8   TYA               ; Pass raw $0E or $13. TYA sets N and Z. Unlike the tether wrapper, this code performs no addition, so carry is inherited.
13:D016   8   8   JSL $02C411       ; The same long service consumes the preserved origin.
13:D01A   8   8   RTS
```

### 13:CF6B

Conveyor variant uses the current foreground scroll.

```asm
; Source    M   X   Instruction       Interpretation
13:CF6B   8   8   REP #$21          ; Widen A and clear carry.
```

### 13:CF6D

Calculate a movable origin.

```asm
; Source    M   X   Instruction       Interpretation
13:CF6D  16   8   LDA $1E5D
13:CF70  16   8   CLC
13:CF71  16   8   ADC #$0018
13:CF74  16   8   STA $002C         ; Add 24 to the foreground X scroll.
13:CF77  16   8   LDA $1E60
13:CF7A  16   8   CLC
13:CF7B  16   8   ADC #$00C8
13:CF7E  16   8   STA $002E         ; Add 200 to the Y scroll.
13:CF81  16   8   AND #$00FF
13:CF84  16   8   SEP #$20
```

### 13:CF86

Conveyor also passes the selector directly.

```asm
; Source    M   X   Instruction       Interpretation
13:CF86   8   8   TYA
13:CF87   8   8   JSL $02C411       ; The bank $02 service receives the computed position and the unadjusted selector.
13:CF8B   8   8   RTS
```

### 02:C400

Alternate patch entry without a supplied origin.

```asm
; Source    M   X   Instruction       Interpretation
02:C400   8   8   PHP
02:C401   8   8   SEP #$30
02:C403   8   8   STZ $002C         ; Clear four absolute coordinate bytes. Entering at $C411 skips these writes.
02:C406   8   8   STZ $002D
02:C409   8   8   STZ $002E
02:C40C   8   8   STZ $002F
02:C40F   8   8   BRA $02:C414      ; Join after the other entry saves P.
```

### 02:C411

Patch entry used by all three wrappers.

```asm
; Source    M   X   Instruction       Interpretation
02:C411   8   8   PHP               ; Save the incoming processor status before forcing byte A and indexes.
02:C412   8   8   SEP #$30
```

### 02:C414

Prepare the directory lookup.

```asm
; Source    M   X   Instruction       Interpretation
02:C414   8   8   XBA
02:C415   8   8   LDA #$00
02:C417   8   8   XBA               ; The XBA pair preserves the low selector and clears the hidden accumulator high byte.
02:C418   8   8   ASL A             ; Double as a byte, so selectors differing by bit 7 alias.
02:C419   8   8   TAY
02:C41A   8   8   PHD
02:C41B   8   8   PHB
02:C41C   8   8   LDA #$05
02:C41E   8   8   PHA
02:C41F   8   8   PLB               ; Save the data bank and install $05.
02:C420   8   8   PEA $0000
02:C423   8   8   PLD               ; Set D to zero only after saving the caller page.
02:C424   8   8   REP #$31          ; Widen A and indexes and clear carry.
```

### 02:C426

Resolve stage-relative directory and program pointer.

```asm
; Source    M   X   Instruction       Interpretation
02:C426  16  16   LDA $1FAE
02:C429  16  16   AND #$00FF
02:C42C  16  16   ASL A             ; Double the low stage byte. ASL leaves carry clear.
02:C42D  16  16   TAX
02:C42E  16  16   TYA
02:C42F  16  16   ADC $E739,X       ; At stage $0A the word $0082 at $05:E74D is a relative displacement. Add the doubled patch number to it.
02:C432  16  16   TAX
02:C433  16  16   LDA $E739,X       ; Read the absolute 16-bit program pointer from bank $05 at $E739 plus that sum.
02:C436  16  16   STA $20           ; Retain the base in page-zero $20.
02:C438  16  16   LDX #$5000
02:C43B  16  16   STX $1FE2
02:C43E  16  16   LDX $09C5
02:C441  16  16   STX $1FEE
02:C444  16  16   LDX #$0000
02:C447  16  16   LDA ($20)
02:C449  16  16   BNE $02:C44E      ; A zero first word returns before reading a run.
02:C44B  16  16   JMP $C4EB
```

### 02:C44E

Select the map layer.

```asm
; Source    M   X   Instruction       Interpretation
02:C44E  16  16   LSR A
02:C44F  16  16   BCS $02:C460      ; An odd header retains the foreground defaults. Both tether headers are $02 and choose the second layer.
02:C451  16  16   LDX #$5800
02:C454  16  16   STX $1FE2
02:C457  16  16   LDX $09C8
02:C45A  16  16   STX $1FEE
02:C45D  16  16   LDX #$7E00        ; Set the additional map displacement to $7E00.
02:C460  16  16   STX $28
02:C462  16  16   LDY #$0001        ; The first descriptor begins one byte after the header.
02:C465  16  16   REP #$20
```

### 02:C467

Read a seven-byte run and resolve the next map cell.

```asm
; Source    M   X   Instruction       Interpretation
02:C467  16  16   STZ $1FE6         ; Reset the per-run start flag and accepted count, keeping Y at the descriptor.
02:C46A  16  16   STZ $1FE4
02:C46D  16  16   LDX #$0020
02:C470  16  16   STZ $1FEA
02:C473  16  16   LDA ($20),Y
02:C475  16  16   AND #$007F
02:C478  16  16   BEQ $02:C4EB      ; Low seven bits zero end the program.
02:C47A  16  16   LSR A
02:C47B  16  16   BCC $02:C486      ; Shift bit zero into carry. A vertical run selects stride one and coordinate byte offset two. Horizontal defaults are $20 and zero.
02:C47D  16  16   LDX #$0001
02:C480  16  16   INC $1FEA
02:C483  16  16   INC $1FEA
02:C486  16  16   STX $08
02:C488  16  16   STA $0A           ; Store the remaining cell count from bits 1 through 6. Both tether programs use control $87, count three.
02:C48A  16  16   LDA ($20),Y
02:C48C  16  16   AND #$0081
02:C48F  16  16   STA $1FE8         ; Retain the high bit and direction separately.
02:C492  16  16   INY
02:C493  16  16   LDA ($20),Y
02:C495  16  16   CLC
02:C496  16  16   ADC $2C           ; The first word is zero for the left tether column and $10 for the right. After adding $0FD8 the cell centers are $0FD8 and $0FE8.
02:C498  16  16   STA $00
02:C49A  16  16   INY
02:C49B  16  16   INY
02:C49C  16  16   LDA ($20),Y
02:C49E  16  16   CLC
02:C49F  16  16   ADC $2E           ; Both Y displacements are zero. Each column visits $0518, $0528 and $0538.
02:C4A1  16  16   STA $02
02:C4A3  16  16   INY
02:C4A4  16  16   INY
02:C4A5  16  16   LDA ($20),Y
02:C4A7  16  16   CLC
02:C4A8  16  16   ADC $20           ; The third word is relative to the program start, not the run address.
02:C4AA  16  16   STA $24
02:C4AC  16  16   INY
02:C4AD  16  16   INY
02:C4AE  16  16   PHY               ; Save the already advanced parser offset across the scene calculation.
02:C4AF  16  16   LDA $28
02:C4B1  16  16   BNE $02:C4B9      ; Nonzero displacement selects the second-layer scene lookup.
02:C4B3  16  16   JSL $04BF1B
02:C4B7  16  16   BRA $02:C4BD
```

### 02:C4B9

Second-layer coordinate conversion.

```asm
; Source    M   X   Instruction       Interpretation
02:C4B9  16  16   JSL $04BF1F       ; The helper returns the cell byte offset in word A.
```

### 02:C4BD

Commit one cell and advance the run.

```asm
; Source    M   X   Instruction       Interpretation
02:C4BD  16  16   PLY
02:C4BE  16  16   CLC
02:C4BF  16  16   ADC $28           ; Add the layer displacement to the scene byte offset.
02:C4C1  16  16   TAX
02:C4C2  16  16   LDA ($24)
02:C4C4  16  16   STA $7E2800,X     ; The CPU map write happens before the separate viewport test.
02:C4C8  16  16   JSR $C4EF         ; Count the cell for follow-up work only if accepted by the range test.
02:C4CB  16  16   INC $24           ; Move the source pointer by two.
02:C4CD  16  16   INC $24
02:C4CF  16  16   PHX
02:C4D0  16  16   LDX $1FEA
02:C4D3  16  16   LDA $00,X
02:C4D5  16  16   CLC
02:C4D6  16  16   ADC #$0010        ; Add sixteen to X or Y as selected by $1FEA.
02:C4D9  16  16   STA $00,X
02:C4DB  16  16   PLX
02:C4DC  16  16   DEC $0A
02:C4DE  16  16   BNE $02:C4AE      ; Loop until the word count reaches zero.
02:C4E0  16  16   LDA $1FE4
02:C4E3  16  16   BEQ $02:C4E8      ; With no accepted cells skip follow-up work and read the next descriptor.
02:C4E5  16  16   JSR $C55A
02:C4E8  16  16   JMP $C467         ; Y still indexes the next seven-byte record.
```

### 02:C4EB

Restore the caller context.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EB  16  16   PLB               ; Restore DB then D.
02:C4EC  16  16   PLD
02:C4ED  16  16   PLP               ; PLP restores M, X and all saved status bits, including the carry from the wrapper. Register values are not restored.
```

### 02:C4EE

Return from the long call.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EE   8   8   RTL               ; The reviewed wrappers resume with byte A and indexes.
```

### 04:BF1B

Foreground cell calculation.

```asm
; Source    M   X   Instruction       Interpretation
04:BF1B  16  16   JSR $BF2F         ; Use the first scene table.
04:BF1E  16  16   RTL
```

### 04:BF1F

Second-layer cell calculation.

```asm
; Source    M   X   Instruction       Interpretation
04:BF1F  16  16   JSR $BF23         ; The tether path uses this alternate entry.
04:BF22  16  16   RTL
```

### 04:BF23

Second-layer scene table pointer.

```asm
; Source    M   X   Instruction       Interpretation
04:BF23  16  16   LDA #$EC00
04:BF26  16  16   STA $10           ; Place $EC00 in $10.
04:BF28  16  16   LDA #$007E
04:BF2B  16  16   STA $12           ; The low byte at $12 supplies bank $7E.
04:BF2D  16  16   BRA $04:BF39
```

### 04:BF2F

First-layer scene table pointer.

```asm
; Source    M   X   Instruction       Interpretation
04:BF2F  16  16   LDA #$E800
04:BF32  16  16   STA $10           ; Only the low word differs, selecting $7E:E800.
04:BF34  16  16   LDA #$007E
04:BF37  16  16   STA $12
```

### 04:BF39

Resolve an integer position into a scene and cell offset.

```asm
; Source    M   X   Instruction       Interpretation
04:BF39  16  16   LDA $02
04:BF3B  16  16   AND #$00F0        ; The low Y nibble is discarded. Each 16-cell row occupies 32 bytes.
04:BF3E  16  16   ASL A
04:BF3F  16  16   STA $04
04:BF41  16  16   LDA $00
04:BF43  16  16   AND #$00FF
04:BF46  16  16   LSR A
04:BF47  16  16   LSR A
04:BF48  16  16   LSR A
04:BF49  16  16   AND #$FFFE        ; Form the horizontal byte offset from bits 4 through 7 of X.
04:BF4C  16  16   CLC
04:BF4D  16  16   ADC $04
04:BF4F  16  16   STA $06           ; For the two tether columns the first offsets are $3A and $3C, increasing by $20 per row.
04:BF51  16  16   LDA $00
04:BF53  16  16   XBA
04:BF54  16  16   AND #$001F
04:BF57  16  16   STA $04           ; Extract the low five bits of the scene column.
04:BF59  16  16   LDA $02
04:BF5B  16  16   AND #$1F00
04:BF5E  16  16   LSR A
04:BF5F  16  16   LSR A
04:BF60  16  16   LSR A
04:BF61  16  16   CLC
04:BF62  16  16   ADC $04           ; Add 32 times the low five bits of the scene row. All six positions use scene index $AF.
04:BF64  16  16   TAY
04:BF65  16  16   LDA [$10],Y       ; The six tether cells share runtime scene index $AF, read at $7E:ECAF. The program does not hard-code the scene number.
04:BF67  16  16   AND #$00FF
04:BF6A  16  16   TAY
04:BF6B  16  16   XBA
04:BF6C  16  16   ASL A
04:BF6D  16  16   CLC
04:BF6E  16  16   ADC $06           ; Add the cell offset to the scene number times $0200, retaining the word result.
04:BF70  16  16   TAX               ; A and X agree on return. The caller restores Y.
04:BF71  16  16   RTS
```

### 80:DD20

Type 3 actor dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; The placed Press Disposer has ID $5A. The program bank is $80 for the bridge table.
```

### 80:FCC9

Controller bridge for type 3 ID $5A.

```asm
; Source    M   X   Instruction       Interpretation
80:FCC9   8   8   JSL $13C5FD       ; The long operand selects logical bank $13. The four short calls retain that program bank.
80:FCCD   8   8   RTS
```

### 13:C5FD

Parent and component controller.

```asm
; Source    M   X   Instruction       Interpretation
13:C5FD   8   8   LDX $01
13:C5FF   8   8   JSR ($C603,X)     ; Primary state is an even byte offset. The component state is selected separately.
13:C602   8   8   RTL
```

### 13:C60F

Setup dispatch.

```asm
; Source    M   X   Instruction       Interpretation
13:C60F   8   8   LDX $02
13:C611   8   8   JSR ($C615,X)     ; The tether setup is at index $08.
13:C614   8   8   RTS
```

### 13:C715

Initialize the tether component.

```asm
; Source    M   X   Instruction       Interpretation
13:C715   8   8   JSL $02E15C
13:C719   8   8   LDA #$15
13:C71B   8   8   JSL $04B967       ; Start control $15.
13:C71F   8   8   LDA #$01
13:C721   8   8   STA $30           ; Set the hidden latch.
13:C723   8   8   JSR $CE4E         ; Run the common component setup.
13:C726   8   8   LDA #$0D
13:C728   8   8   STA $28
13:C72A   8   8   LDA #$06
13:C72C   8   8   STA $12
13:C72E   8   8   REP #$20
```

### 13:C730

Install the contact pointer word.

```asm
; Source    M   X   Instruction       Interpretation
13:C730  16   8   LDA #$CE6B
13:C733  16   8   STA $20           ; Store the descriptor word before restoring byte A.
13:C735  16   8   SEP #$20
```

### 13:C737

Choose the active tether branch.

```asm
; Source    M   X   Instruction       Interpretation
13:C737   8   8   LDA #$04
13:C739   8   8   STA $02           ; Use component offset four when the parent dispatcher selects the active component table.
13:C73B   8   8   RTS
```

### 13:C7C5

Active component dispatch.

```asm
; Source    M   X   Instruction       Interpretation
13:C7C5   8   8   LDX $02
13:C7C7   8   8   JSR ($C7CB,X)     ; The nozzle uses offset two and the tether uses four. Neither is the stage placement parameter.
13:C7CA   8   8   RTS
```

### 13:CABF

Validate the tether owner before dispatch.

```asm
; Source    M   X   Instruction       Interpretation
13:CABF   8   8   REP #$10          ; Use a word index for the owner address.
```

### 13:CAC1

Check the linked header and primary state.

```asm
; Source    M   X   Instruction       Interpretation
13:CAC1   8  16   LDX $3E
13:CAC3   8  16   LDA $0000,X
13:CAC6   8  16   BEQ $13:CAE6      ; An empty record skips the patch states.
13:CAC8   8  16   LDA $0001,X
13:CACB   8  16   CMP #$04
13:CACD   8  16   BEQ $13:CAE6      ; A parent in state four takes the same alternate exit.
13:CACF   8  16   SEP #$10
```

### 13:CAD1

Five tether phases share a post-update path.

```asm
; Source    M   X   Instruction       Interpretation
13:CAD1   8   8   LDX $03
13:CAD3   8   8   JSR ($CAEC,X)     ; The 16-bit program-bank words are indexed by the unscaled even +$03.
13:CAD6   8   8   JSR $D165         ; Apply the owner displacement after the phase service.
13:CAD9   8   8   JSL $04CB74
13:CADD   8   8   LDA $03
13:CADF   8   8   BEQ $13:CAE5      ; No position submission when the phase returned to zero.
13:CAE1   8   8   JSL $02D636
13:CAE5   8   8   RTS
```

### 13:CAE6

Invalid owner exit.

```asm
; Source    M   X   Instruction       Interpretation
13:CAE6   8  16   SEP #$10          ; Restore byte indexes first.
```

### 13:CAE8

Skip the patch handler.

```asm
; Source    M   X   Instruction       Interpretation
13:CAE8   8   8   JSR $CEB7         ; Schedule teardown through $CEB7. This exit contains no explicit closure request.
13:CAEB   8   8   RTS
```

### 13:CEB7

Component teardown.

```asm
; Source    M   X   Instruction       Interpretation
13:CEB7   8   8   LDA #$04
13:CEB9   8   8   STA $01           ; Set primary state four, clear both nested selectors and seed +$3B with four.
13:CEBB   8   8   STZ $02
13:CEBD   8   8   STZ $03
13:CEBF   8   8   LDA #$04
13:CEC1   8   8   STA $3B
13:CEC3   8   8   RTS
```

### 13:CAF6

Hidden phase and the only opening call.

```asm
; Source    M   X   Instruction       Interpretation
13:CAF6   8   8   LDA $7FCD90
13:CAFA   8   8   CMP #$06
13:CAFC   8   8   BEQ $13:CB18      ; Six while hidden only consumes the request.
13:CAFE   8   8   CMP #$01
13:CB00   8   8   BNE $13:CB17      ; Any other value except one returns.
13:CB02   8   8   LDY #$01          ; Load an eight-bit selector of one.
13:CB04   8   8   JSR $CFE6         ; Call the bank $13 wrapper before advancing the phase.
13:CB07   8   8   LDA #$02
13:CB09   8   8   STA $03           ; Install phase two, clear the hidden latch and seed a single cycle.
13:CB0B   8   8   STZ $30
13:CB0D   8   8   LDA #$01
13:CB0F   8   8   STA $3B
13:CB11   8   8   LDA #$02
13:CB13   8   8   JSL $04B967       ; Initialize control two independently of any return value from the patch service.
13:CB17   8   8   RTS
```

### 13:CB18

Acknowledge six while hidden.

```asm
; Source    M   X   Instruction       Interpretation
13:CB18   8   8   LDA #$00
13:CB1A   8   8   STA $7FCD90       ; Clear the shared request with no map write.
13:CB1E   8   8   RTS
```

### 13:CB1F

Opening phase checks cancellation before the marker.

```asm
; Source    M   X   Instruction       Interpretation
13:CB1F   8   8   LDA $7FCD90
13:CB23   8   8   CMP #$06
13:CB25   8   8   BEQ $13:CB63      ; A request of six goes directly to the first closure call.
13:CB27   8   8   LDA $0F
13:CB29   8   8   BPL $13:CB5E      ; A nonnegative control byte only advances.
13:CB2B   8   8   LDA #$03
13:CB2D   8   8   JSL $04B967
13:CB31   8   8   JSL $04D308       ; Read the target direction before setting the velocity.
13:CB35   8   8   CMP #$11
13:CB37   8   8   BPL $13:CB3B
13:CB39   8   8   LDA #$11
13:CB3B   8   8   JSR $D02E
13:CB3E   8   8   LDY #$03
13:CB40   8   8   JSR $D094         ; Attempt four link allocations in the order three, zero, one, two.
13:CB43   8   8   LDY #$00
13:CB45   8   8   JSR $D094
13:CB48   8   8   LDY #$01
13:CB4A   8   8   JSR $D094
13:CB4D   8   8   LDY #$02
13:CB4F   8   8   JSR $D094
13:CB52   8   8   LDA #$30
13:CB54   8   8   JSL $01802B       ; Issue the control request after all attempts.
13:CB58   8   8   LDA #$04
13:CB5A   8   8   STA $03           ; Select phase four regardless of the available child count.
13:CB5C   8   8   STZ $35
13:CB5E   8   8   JSL $04B94A
13:CB62   8   8   RTS
```

### 13:CB63

Close on cancellation during opening.

```asm
; Source    M   X   Instruction       Interpretation
13:CB63   8   8   STZ $03           ; Reset the phase first.
13:CB65   8   8   LDY #$00
13:CB67   8   8   JSR $CFE6         ; Y = zero selects patch $0F.
13:CB6A   8   8   LDA #$00
13:CB6C   8   8   STA $7FCD90       ; Only after the call clear $7F:CD90. The normal +$30 write is absent.
13:CB70   8   8   RTS
```

### 13:CB71

Extension phase.

```asm
; Source    M   X   Instruction       Interpretation
13:CB71   8   8   JSL $02D78E
13:CB75   8   8   JSL $04C0F7
13:CB79   8   8   LDA $2B
13:CB7B   8   8   BNE $13:CB8B      ; Terrain contact goes directly to reversal.
13:CB7D   8   8   JSL $04CB31
13:CB81   8   8   BEQ $13:CB92      ; With neither terrain nor player contact keep extending.
13:CB83   8   8   LDA #$01
13:CB85   8   8   STA $35
13:CB87   8   8   JSL $04D034       ; Set the hold state before reversal on the player path.
13:CB8B   8   8   JSR $D01B         ; Complement both velocity words. There is no +1 in this helper.
13:CB8E   8   8   LDA #$06
13:CB90   8   8   STA $03
13:CB92   8   8   RTS
```

### 13:CB93

Retract and enter closure.

```asm
; Source    M   X   Instruction       Interpretation
13:CB93   8   8   JSL $02D78E
13:CB97   8   8   LDA $35
13:CB99   8   8   BEQ $13:CBA3      ; Only run the player checks while holding.
13:CB9B   8   8   JSR $D042
13:CB9E   8   8   BNE $13:CBA3      ; A nonzero release result bypasses the coordinate copy.
13:CBA0   8   8   JSR $D05D
13:CBA3   8   8   JSR $D06C
13:CBA6   8   8   BNE $13:CBB6      ; Continue retracting when the low X byte is below $D8.
13:CBA8   8   8   LDA #$16
13:CBAA   8   8   JSL $04B967
13:CBAE   8   8   LDA #$3C
13:CBB0   8   8   STA $39           ; After reaching the threshold, arm 60 calls and enter phase eight.
13:CBB2   8   8   LDA #$08
13:CBB4   8   8   STA $03
13:CBB6   8   8   RTS
```

### 13:CBB7

Closing phase and normal completion.

```asm
; Source    M   X   Instruction       Interpretation
13:CBB7   8   8   LDA $7FCD90
13:CBBB   8   8   CMP #$06
13:CBBD   8   8   BEQ $13:CBF2      ; A request of six cancels before any countdown or control update.
13:CBBF   8   8   LDA $0F
13:CBC1   8   8   BPL $13:CBC9      ; On a negative control byte reselect $15 before decrementing.
13:CBC3   8   8   LDA #$15
13:CBC5   8   8   JSL $04B967
13:CBC9   8   8   DEC $39
13:CBCB   8   8   BNE $13:CBE2      ; A remaining positive count advances control without closing.
13:CBCD   8   8   DEC $3B
13:CBCF   8   8   BNE $13:CBE7      ; A nonzero remaining cycle count restarts phase two without a new opening patch.
13:CBD1   8   8   LDA #$00
13:CBD3   8   8   STA $7FCD90       ; Clear the request and reset the phase before the normal closure call.
13:CBD7   8   8   STZ $03
13:CBD9   8   8   LDA #$01
13:CBDB   8   8   STA $30           ; Set the hidden latch here. Neither explicit cancellation writes it.
13:CBDD   8   8   LDY #$00
13:CBDF   8   8   JSR $CFE6         ; Y = zero. This is the third of the four direct callers.
13:CBE2   8   8   JSL $04B94A       ; Advance the control on the normal completion path.
13:CBE6   8   8   RTS
```

### 13:CBE7

Possible repeat.

```asm
; Source    M   X   Instruction       Interpretation
13:CBE7   8   8   LDA #$02
13:CBE9   8   8   JSL $04B967
13:CBED   8   8   LDA #$02
13:CBEF   8   8   STA $03           ; Return to phase two. The normal entry seeds one cycle so it ordinarily takes the completion path.
13:CBF1   8   8   RTS
```

### 13:CBF2

Cancel during closing.

```asm
; Source    M   X   Instruction       Interpretation
13:CBF2   8   8   STZ $03
13:CBF4   8   8   LDY #$00
13:CBF6   8   8   JSR $CFE6         ; Reset the phase first and use Y = zero for the fourth direct call.
13:CBF9   8   8   LDA #$00
13:CBFB   8   8   STA $7FCD90       ; Clear the shared request after patching. Skip the ordinary control step and the +$30 write.
13:CBFF   8   8   RTS
```

### 13:D01B

Reverse both velocity components.

```asm
; Source    M   X   Instruction       Interpretation
13:D01B   8   8   REP #$20          ; Use a word operation on each component.
```

### 13:D01D

Bitwise complement before the return trip.

```asm
; Source    M   X   Instruction       Interpretation
13:D01D  16   8   LDA $1C
13:D01F  16   8   EOR #$FFFF
13:D022  16   8   STA $1C           ; Store ~VY. The next word is handled identically.
13:D024  16   8   LDA $1A
13:D026  16   8   EOR #$FFFF
13:D029  16   8   STA $1A           ; For a word v this is -v-1 modulo 65536. As an arithmetic example, $0200 becomes $FDFF. Ordinary negation would yield $FE00.
13:D02B  16   8   SEP #$20
```

### 13:D02D

Resume extension handler.

```asm
; Source    M   X   Instruction       Interpretation
13:D02D   8   8   RTS               ; The caller then selects phase six.
```

### 13:D06C

Test the tether X threshold.

```asm
; Source    M   X   Instruction       Interpretation
13:D06C   8   8   REP #$20          ; Widen the accumulator.
```

### 13:D06E

Clamp the returned tip to the foreground origin.

```asm
; Source    M   X   Instruction       Interpretation
13:D06E  16   8   LDA $05
13:D070  16   8   AND #$00FF        ; Only the low X byte is compared.
13:D073  16   8   CMP #$00D8
13:D076  16   8   BMI $13:D08F      ; For the masked range, a negative difference means below 216.
13:D078  16   8   LDA $1E5D
13:D07B  16   8   CLC
13:D07C  16   8   ADC #$00D8
13:D07F  16   8   STA $05           ; At threshold write foreground X plus 216.
13:D081  16   8   LDA $1E60
13:D084  16   8   CLC
13:D085  16   8   ADC #$002B
13:D088  16   8   STA $08           ; Write foreground Y plus 43. These tip coordinates do not supply the fixed background origin.
13:D08A  16   8   SEP #$20
```

### 13:D08C

Ready to close.

```asm
; Source    M   X   Instruction       Interpretation
13:D08C   8   8   LDA #$00          ; Zero sets Z for the branch at $13:CBA6.
13:D08E   8   8   RTS
```

### 13:D08F

Still returning.

```asm
; Source    M   X   Instruction       Interpretation
13:D08F  16   8   SEP #$20          ; Restore byte A.
```

### 13:D091

Keep the closure timer inactive.

```asm
; Source    M   X   Instruction       Interpretation
13:D091   8   8   LDA #$01          ; One clears Z.
13:D093   8   8   RTS
```

### 13:D094

Link attempt from the opening marker.

```asm
; Source    M   X   Instruction       Interpretation
13:D094   8   8   REP #$10          ; Widen X before the allocator.
```

### 13:D096

Allocate one type-three child.

```asm
; Source    M   X   Instruction       Interpretation
13:D096   8  16   JSL $02D8A7       ; The result uses Z with word X.
```

### 13:D09A

Prepare a link only on success.

```asm
; Source    M   X   Instruction       Interpretation
13:D09A   8  16   BNE $13:D0CB      ; Failure skips this link, but the next attempt is independent.
13:D09C   8  16   INC $0000,X
13:D09F   8  16   LDA #$67
13:D0A1   8  16   STA $000A,X       ; The spawned ID is $67. The patch calls execute on the $5A component.
13:D0A4   8  16   LDA $18
13:D0A6   8  16   STA $0018,X
13:D0A9   8  16   LDA $16
13:D0AB   8  16   STA $0016,X
13:D0AE   8  16   LDA $11
13:D0B0   8  16   STA $0011,X
13:D0B3   8  16   STZ $0002,X
13:D0B6   8  16   JSR $D0CE         ; Select a velocity based on the supplied link index.
13:D0B9   8  16   REP #$20
```

### 13:D0BB

Position and bind the link.

```asm
; Source    M   X   Instruction       Interpretation
13:D0BB  16  16   LDA $05
13:D0BD  16  16   STA $0005,X
13:D0C0  16  16   LDA $08
13:D0C2  16  16   STA $0008,X
13:D0C5  16  16   TDC
13:D0C6  16  16   STA $003E,X       ; The link points to the tether. The tether itself points to the press.
13:D0C9  16  16   SEP #$20
```

### 13:D0CB

Common allocation return.

```asm
; Source    M   X   Instruction       Interpretation
13:D0CB   8  16   SEP #$10          ; Both outcomes restore byte indexes here, unlike the parent component allocator at $13:CD31.
```

### 13:D0CD

Resume opening.

```asm
; Source    M   X   Instruction       Interpretation
13:D0CD   8   8   RTS               ; Each call resumes the same opening handler.
```

### 02:C4EF

Track the accepted cells in one run.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EF  16  16   JSR $C509
02:C4F2  16  16   BEQ $02:C4F6      ; BEQ precedes BCS. Exact equality at either returned comparison is accepted.
02:C4F4  16  16   BCS $02:C508      ; Only unsigned greater-than rejects.
02:C4F6  16  16   INC $1FE4
02:C4F9  16  16   LDA $1FE6
02:C4FC  16  16   BNE $02:C508      ; Record the first accepted address once.
02:C4FE  16  16   INC $1FE6
02:C501  16  16   LDA $24
02:C503  16  16   STA $1C
02:C505  16  16   JSR $C719         ; Compute follow-up destination using the current cell.
02:C508  16  16   RTS
```

### 02:C509

Choose layer scroll pointers and compare aligned centers.

```asm
; Source    M   X   Instruction       Interpretation
02:C509  16  16   LDA #$1E5D
02:C50C  16  16   STA $14
02:C50E  16  16   LDA #$1E60
02:C511  16  16   STA $18
02:C513  16  16   LDA $28
02:C515  16  16   BEQ $02:C521      ; A zero layer displacement keeps the first pair.
02:C517  16  16   LDA #$1E9D
02:C51A  16  16   STA $14           ; The two tether programs select $1E9D and $1EA0.
02:C51C  16  16   LDA #$1EA0
02:C51F  16  16   STA $18
02:C521  16  16   LDA ($14)
02:C523  16  16   CLC
02:C524  16  16   ADC #$0080
02:C527  16  16   STA $22
02:C529  16  16   LDA $00
02:C52B  16  16   AND #$FFF0
02:C52E  16  16   CLC
02:C52F  16  16   ADC #$0008
02:C532  16  16   SEC
02:C533  16  16   SBC $22
02:C535  16  16   CLC
02:C536  16  16   ADC #$0098
02:C539  16  16   CMP #$0130        ; Compare (cell center X minus scroll X plus 24) modulo 65536 with $0130.
02:C53C  16  16   BCS $02:C559      ; At or above this boundary return immediately, so equality bypasses the Y test.
02:C53E  16  16   LDA ($18)
02:C540  16  16   CLC
02:C541  16  16   ADC #$0070
02:C544  16  16   STA $22
02:C546  16  16   LDA $02
02:C548  16  16   AND #$FFF0
02:C54B  16  16   CLC
02:C54C  16  16   ADC #$0008
02:C54F  16  16   SEC
02:C550  16  16   SBC $22
02:C552  16  16   CLC
02:C553  16  16   ADC #$0078
02:C556  16  16   CMP #$00F0        ; Otherwise compare (center Y minus scroll Y plus 8) modulo 65536 with $00F0.
02:C559  16  16   RTS               ; The caller consumes both Z and C. These flags do not undo the earlier map store.
```

### 02:C719

Compute the initial destination for the accepted run.

```asm
; Source    M   X   Instruction       Interpretation
02:C719  16  16   LDA $00
02:C71B  16  16   AND #$0100
02:C71E  16  16   ASL A
02:C71F  16  16   ASL A
02:C720  16  16   CLC
02:C721  16  16   ADC $1FE2
02:C724  16  16   STA $0C           ; Add $0400 when bit 8 of X is set.
02:C726  16  16   LDA $00
02:C728  16  16   AND #$00F0
02:C72B  16  16   LSR A
02:C72C  16  16   LSR A
02:C72D  16  16   LSR A
02:C72E  16  16   STA $0E           ; Form the low horizontal offset from X bits 4 through 7.
02:C730  16  16   LDA $02
02:C732  16  16   AND #$00F0
02:C735  16  16   ASL A
02:C736  16  16   ASL A
02:C737  16  16   CLC
02:C738  16  16   ADC $0E
02:C73A  16  16   ADC $0C
02:C73C  16  16   STA $0C           ; With the first cells accepted, these two runs start at $5C5A and $5C5C.
02:C73E  16  16   RTS
```

### 02:C55A

Check run orientation for follow-up processing.

```asm
; Source    M   X   Instruction       Interpretation
02:C55A  16  16   PHY
02:C55B  16  16   LDA $08
02:C55D  16  16   LSR A
02:C55E  16  16   BCS $02:C567      ; The low stride bit is one for the vertical tether runs.
02:C560  16  16   JSR $C584
02:C563  16  16   BCS $02:C57F      ; Carry set means no split for a horizontal run.
02:C565  16  16   BRA $02:C56C
```

### 02:C567

Process a vertical run or its two fragments.

```asm
; Source    M   X   Instruction       Interpretation
02:C567  16  16   JSR $C5E9
02:C56A  16  16   BCS $02:C57F      ; Carry set skips the initial fragment and processes the intact run once.
02:C56C  16  16   JSR $C643         ; If split, process the wrapped fragment first.
02:C56F  16  16   LDA $0012
02:C572  16  16   STA $0C
02:C574  16  16   LDA $001E
02:C577  16  16   STA $1C
02:C579  16  16   LDA $0026
02:C57C  16  16   STA $1FE4
02:C57F  16  16   JSR $C643         ; Process the remaining segment and restore Y. Transfer contents are outside this trace.
02:C582  16  16   PLY
02:C583  16  16   RTS
```

### 02:C5E9

Vertical split check.

```asm
; Source    M   X   Instruction       Interpretation
02:C5E9  16  16   LDA $1FE4
02:C5EC  16  16   DEC A
02:C5ED  16  16   ASL A
02:C5EE  16  16   ASL A
02:C5EF  16  16   ASL A
02:C5F0  16  16   ASL A
02:C5F1  16  16   ASL A
02:C5F2  16  16   ASL A
02:C5F3  16  16   CLC
02:C5F4  16  16   ADC $0C           ; Compute the last destination from first + 64 times (accepted count minus one).
02:C5F6  16  16   STA $22
02:C5F8  16  16   LDA $0C
02:C5FA  16  16   ORA #$03E0
02:C5FD  16  16   CMP $22
02:C5FF  16  16   BCS $02:C642      ; Return with carry set if the last address fits before or at the boundary. Both ordinary three-cell tether runs fit.
02:C601  16  16   LDA $0C
02:C603  16  16   STA $0012
02:C606  16  16   LDA $1C
02:C608  16  16   STA $001E
02:C60B  16  16   LDA $1FE4
02:C60E  16  16   STA $0026
02:C611  16  16   LDA $0C
02:C613  16  16   ORA #$03E0
02:C616  16  16   CLC
02:C617  16  16   ADC #$0020
02:C61A  16  16   SEC
02:C61B  16  16   SBC $0C
02:C61D  16  16   LSR A
02:C61E  16  16   LSR A
02:C61F  16  16   LSR A
02:C620  16  16   LSR A
02:C621  16  16   LSR A
02:C622  16  16   LSR A
02:C623  16  16   STA $0026         ; If a split is required, save the leading count.
02:C626  16  16   EOR #$FFFF
02:C629  16  16   INC A
02:C62A  16  16   CLC
02:C62B  16  16   ADC $1FE4
02:C62E  16  16   STA $1FE4
02:C631  16  16   LDA $0026
02:C634  16  16   ASL A
02:C635  16  16   CLC
02:C636  16  16   ADC $1C
02:C638  16  16   STA $1C           ; Advance the word source by twice that count.
02:C63A  16  16   LDA $0C
02:C63C  16  16   AND #$FC1F
02:C63F  16  16   STA $0C
02:C641  16  16   CLC               ; Return clear to request two segments.
02:C642  16  16   RTS
```

### 13:C6D0

Conveyor activation.

```asm
; Source    M   X   Instruction       Interpretation
13:C6D0   8   8   LDY #$0C
13:C6D2   8   8   JSR $CF6B         ; Pass $0C to the scroll-relative variant.
```

### 13:C967

Conveyor restoration after a shared flag.

```asm
; Source    M   X   Instruction       Interpretation
13:C967   8   8   LDA $7FCD97
13:C96B   8   8   BEQ $13:C97A      ; Skip while the flag is zero.
13:C96D   8   8   LDA #$32
13:C96F   8   8   STA $39
13:C971   8   8   LDY #$0D
13:C973   8   8   JSR $CF6B         ; Pass $0D to the conveyor helper.
13:C976   8   8   LDA #$06
13:C978   8   8   STA $03
13:C97A   8   8   RTS
```

### 13:CCC5

Conveyor restoration in the other branch.

```asm
; Source    M   X   Instruction       Interpretation
13:CCC5   8   8   LDY #$0D
13:CCC7   8   8   JSR $CF6B         ; Also selects $0D with no added selector bias.
```

### 13:C97B

Adjacent nozzle dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
13:C97B   8   8   LDA $38
13:C97D   8   8   TSB $11
13:C97F   8   8   JSR $D165         ; Update vertical position from the owner.
13:C982   8   8   REP #$10          ; Prepare a word owner index.
```

### 13:C984

Validate the nozzle owner.

```asm
; Source    M   X   Instruction       Interpretation
13:C984   8  16   LDX $3E
13:C986   8  16   LDA $0000,X
13:C989   8  16   BEQ $13:C9AA      ; An empty header bypasses the nozzle patch states.
13:C98B   8  16   LDA $0001,X
13:C98E   8  16   CMP #$04
13:C990   8  16   BEQ $13:C9AA      ; Owner state four also redirects to teardown.
13:C992   8  16   SEP #$10
```

### 13:C994

Select a nozzle phase independently of the tether.

```asm
; Source    M   X   Instruction       Interpretation
13:C994   8   8   LDX $03
13:C996   8   8   JSR ($C9B9,X)     ; Six even offsets choose separate nozzle states.
13:C999   8   8   JSL $02D636
13:C99D   8   8   JSL $04CB74
13:C9A1   8   8   BMI $13:C9B0      ; A negative result schedules the delayed destruction path.
13:C9A3   8   8   BEQ $13:C9A9
13:C9A5   8   8   LDA #$0E
13:C9A7   8   8   TRB $11
13:C9A9   8   8   RTS
```

### 13:C9AA

Bypass nozzle updates.

```asm
; Source    M   X   Instruction       Interpretation
13:C9AA   8  16   SEP #$10          ; Restore byte indexes on early exit.
```

### 13:C9AC

Invalid nozzle owner.

```asm
; Source    M   X   Instruction       Interpretation
13:C9AC   8   8   JSR $CEB7         ; Use the shared teardown.
13:C9AF   8   8   RTS
```

### 13:C9B0

Begin the destruction delay.

```asm
; Source    M   X   Instruction       Interpretation
13:C9B0   8   8   LDA #$20
13:C9B2   8   8   STA $39           ; Set 32 calls before the final nozzle request.
13:C9B4   8   8   LDA #$0A
13:C9B6   8   8   STA $03
13:C9B8   8   8   RTS
```

### 13:C9C5

Initialize the nozzle sequence.

```asm
; Source    M   X   Instruction       Interpretation
13:C9C5   8   8   LDA $7FCD90
13:C9C9   8   8   CMP #$02
13:C9CB   8   8   BNE $13:C9FF      ; Only request two starts the sequence.
13:C9CD   8   8   LDA #$02
13:C9CF   8   8   STA $3B
13:C9D1   8   8   LDA #$02
13:C9D3   8   8   STA $3A
13:C9D5   8   8   LDY #$00
13:C9D7   8   8   JSR $D197         ; Attempt the three associated parts.
13:C9DA   8   8   LDY #$01
13:C9DC   8   8   JSR $D197
13:C9DF   8   8   LDY #$02
13:C9E1   8   8   JSR $D197
13:C9E4   8   8   LDA #$04
13:C9E6   8   8   STA $39           ; Arm a four-call displacement.
13:C9E8   8   8   REP #$20
```

### 13:C9EA

Initialize the nozzle velocity pair.

```asm
; Source    M   X   Instruction       Interpretation
13:C9EA  16   8   LDA #$0200
13:C9ED  16   8   STA $1A           ; Both words start at $0200.
13:C9EF  16   8   LDA #$0200
13:C9F2  16   8   STA $1C
13:C9F4  16   8   SEP #$20
```

### 13:C9F6

Adjacent nozzle opening request.

```asm
; Source    M   X   Instruction       Interpretation
13:C9F6   8   8   LDA #$02
13:C9F8   8   8   STA $03
13:C9FA   8   8   LDY #$0E
13:C9FC   8   8   JSR $D002         ; Y = $0E goes unchanged to $13:D002.
13:C9FF   8   8   RTS
```

### 13:CA00

Nozzle first motion interval.

```asm
; Source    M   X   Instruction       Interpretation
13:CA00   8   8   JSL $02D78E
13:CA04   8   8   DEC $39
13:CA06   8   8   BNE $13:CA24      ; Only expiration reverses motion.
13:CA08   8   8   LDA #$04
13:CA0A   8   8   STA $39
13:CA0C   8   8   REP #$20
```

### 13:CA0E

Nozzle reversal uses complement plus one.

```asm
; Source    M   X   Instruction       Interpretation
13:CA0E  16   8   LDA $1A
13:CA10  16   8   EOR #$FFFF
13:CA13  16   8   INC A             ; The nozzle increments the complemented word. The tether helper at $D01B omits that increment.
13:CA14  16   8   STA $1A
13:CA16  16   8   LDA $1C
13:CA18  16   8   EOR #$FFFF
13:CA1B  16   8   INC A
13:CA1C  16   8   STA $1C
13:CA1E  16   8   SEP #$20
```

### 13:CA20

Next nozzle interval.

```asm
; Source    M   X   Instruction       Interpretation
13:CA20   8   8   LDA #$04
13:CA22   8   8   STA $03           ; Select the inward motion phase.
13:CA24   8   8   RTS
```

### 13:CA25

Inward interval.

```asm
; Source    M   X   Instruction       Interpretation
13:CA25   8   8   JSL $02D78E
13:CA29   8   8   DEC $39
13:CA2B   8   8   BNE $13:CA34      ; On expiration call the shot helper and advance to phase six.
13:CA2D   8   8   JSR $CDD0
13:CA30   8   8   LDA #$06
13:CA32   8   8   STA $03
13:CA34   8   8   RTS
```

### 13:CA35

Choose nozzle closure or another shot.

```asm
; Source    M   X   Instruction       Interpretation
13:CA35   8   8   LDA $7FCD90
13:CA39   8   8   CMP #$05
13:CA3B   8   8   BEQ $13:CA60      ; A request of five selects immediate closure.
13:CA3D   8   8   DEC $3A
13:CA3F   8   8   BNE $13:CA49
13:CA41   8   8   DEC $3B
13:CA43   8   8   BEQ $13:CA6E      ; An exhausted pair counter selects the timed closure path.
13:CA45   8   8   LDA #$02
13:CA47   8   8   STA $3A
13:CA49   8   8   LDA #$04
13:CA4B   8   8   STA $39
13:CA4D   8   8   REP #$20
```

### 13:CA4F

Reinitialize nozzle velocity.

```asm
; Source    M   X   Instruction       Interpretation
13:CA4F  16   8   LDA #$0200
13:CA52  16   8   STA $1A           ; Reset both velocity words before another pass.
13:CA54  16   8   LDA #$0200
13:CA57  16   8   STA $1C
13:CA59  16   8   SEP #$20
```

### 13:CA5B

Repeat.

```asm
; Source    M   X   Instruction       Interpretation
13:CA5B   8   8   LDA #$02
13:CA5D   8   8   STA $03           ; Reenter phase two.
13:CA5F   8   8   RTS
```

### 13:CA60

Nozzle closure on cancellation.

```asm
; Source    M   X   Instruction       Interpretation
13:CA60   8   8   LDY #$13
13:CA62   8   8   JSR $D002         ; Raw Y = $13 selects the closed nozzle program.
13:CA65   8   8   LDA #$00
13:CA67   8   8   STA $7FCD90
13:CA6B   8   8   STZ $03
13:CA6D   8   8   RTS
```

### 13:CA6E

Nozzle closure before cooldown.

```asm
; Source    M   X   Instruction       Interpretation
13:CA6E   8   8   LDY #$13
13:CA70   8   8   JSR $D002         ; The same $13 request precedes the 60-call delay.
13:CA73   8   8   LDA #$3C
13:CA75   8   8   STA $39
13:CA77   8   8   LDA #$08
13:CA79   8   8   STA $03
13:CA7B   8   8   RTS
```

### 13:CA7C

Hand control to the tether.

```asm
; Source    M   X   Instruction       Interpretation
13:CA7C   8   8   DEC $39
13:CA7E   8   8   BNE $13:CA88      ; Do not request opening until the timer reaches zero.
13:CA80   8   8   LDA #$01
13:CA82   8   8   STA $7FCD90       ; Write one to the shared request. The tether performs its own separate patch.
13:CA86   8   8   STZ $03
13:CA88   8   8   RTS
```

### 13:CA89

Nozzle destruction path.

```asm
; Source    M   X   Instruction       Interpretation
13:CA89   8   8   DEC $39
13:CA8B   8   8   BNE $13:CA9F      ; Wait until the separate destruction counter expires.
13:CA8D   8   8   LDA #$03
13:CA8F   8   8   STA $7FCD90
13:CA93   8   8   LDY #$0E
13:CA95   8   8   JSR $D002         ; Y = $0E uses the same origin as the earlier opening request.
13:CA98   8   8   JSR $D17E
13:CA9B   8   8   JSR $CEB7
13:CA9E   8   8   RTS
```

### 13:CA9F

Nozzle destruction wait.

```asm
; Source    M   X   Instruction       Interpretation
13:CA9F   8   8   REP #$20          ; Return without changing the shared request.
```

### 13:C64B

Produce the tether part.

```asm
; Source    M   X   Instruction       Interpretation
13:C64B   8   8   LDY #$02          ; On the ordinary successful creation sequence, Y = two for this component.
13:C64D   8   8   JSR $CD2D         ; The helper builds another $5A record. This call precedes the independent creation of links.
```

### 13:CD2D

Request a component.

```asm
; Source    M   X   Instruction       Interpretation
13:CD2D   8   8   JSL $02D8A7       ; The type-three allocator returns word X.
```

### 13:CD31

Assign the component on success.

```asm
; Source    M   X   Instruction       Interpretation
13:CD31   8  16   BNE $13:CD50      ; Z clear skips the writes and also bypasses SEP #$30. Do not assume byte indexes on this failure exit.
13:CD33   8  16   REP #$10
13:CD35   8  16   INC $0000,X
13:CD38   8  16   LDA #$5A
13:CD3A   8  16   STA $000A,X       ; Reuse ID $5A.
13:CD3D   8  16   TYA
13:CD3E   8  16   STA $000B,X       ; Store the component subtype from Y.
13:CD41   8  16   CLC
13:CD42   8  16   ADC #$02
13:CD44   8  16   ASL A
13:CD45   8  16   STA $0002,X       ; For subtype two, (2 + 2) times two yields setup offset eight.
13:CD48   8  16   REP #$20
```

### 13:CD4A

Attach the component to its owner.

```asm
; Source    M   X   Instruction       Interpretation
13:CD4A  16  16   TDC
13:CD4B  16  16   STA $003E,X       ; Write the original D into child +$3E.
13:CD4E  16  16   SEP #$30
```

### 13:CD50

Return to the component producer.

```asm
; Source    M   X   Instruction       Interpretation
13:CD50   8   8   RTS               ; Widths shown on success. Failure keeps word X.
```

### 13:CE4E

Common part position initialization.

```asm
; Source    M   X   Instruction       Interpretation
13:CE4E   8   8   LDA #$39
13:CE50   8   8   STA $11
13:CE52   8   8   STA $38
13:CE54   8   8   LDA $0B           ; Read the subtype, then multiply it by four for paired displacements.
13:CE56   8   8   ASL A
13:CE57   8   8   ASL A
13:CE58   8   8   TAY
13:CE59   8   8   REP #$20
```

### 13:CE5B

Position the actor separately from the patch origin.

```asm
; Source    M   X   Instruction       Interpretation
13:CE5B  16   8   LDA $1E5D
13:CE5E  16   8   CLC
13:CE5F  16   8   ADC $CE9D,Y       ; Read DB:$CE9D plus four times the subtype.
13:CE62  16   8   STA $05
13:CE64  16   8   LDA $1E60
13:CE67  16   8   CLC
13:CE68  16   8   ADC $CE9F,Y       ; Read the second word of the same pair. Neither coordinate feeds $CFE6.
13:CE6B  16   8   STA $08
13:CE6D  16   8   SEP #$20
```

### 13:CE6F

Resume component setup.

```asm
; Source    M   X   Instruction       Interpretation
13:CE6F   8   8   RTS               ; Return with byte A.
```

### 13:D165

After a phase call, follow vertical owner motion.

```asm
; Source    M   X   Instruction       Interpretation
13:D165   8   8   REP #$30          ; Use word offsets and a word owner index.
```

### 13:D167

Add the owner displacement.

```asm
; Source    M   X   Instruction       Interpretation
13:D167  16  16   LDX $3E
13:D169  16  16   LDA $0008,X
13:D16C  16  16   SEC
13:D16D  16  16   SBC $0024,X       ; Subtract the previous owner Y from its current Y.
13:D170  16  16   STA $0000
13:D173  16  16   LDA $08
13:D175  16  16   CLC
13:D176  16  16   ADC $0000
13:D179  16  16   STA $08           ; Add this to the part without changing the fixed map coordinates.
13:D17B  16  16   SEP #$30
```

### 13:D17D

Return from displacement processing.

```asm
; Source    M   X   Instruction       Interpretation
13:D17D   8   8   RTS               ; Both widths return to bytes.
```

### 02:D78E

Tether integrator shared with the nozzle.

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8   8   PHP
02:D78F   8   8   REP #$21          ; Clear carry and select word A.
```

### 02:D791

Integrate horizontal velocity.

```asm
; Source    M   X   Instruction       Interpretation
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A           ; Add a signed 8.8 word starting at the X fraction.
02:D795  16   8   STA $04
02:D797  16   8   SEP #$20
```

### 02:D799

Extend the sign into X high.

```asm
; Source    M   X   Instruction       Interpretation
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0      ; Supply $00 or $FF according to velocity bit 15.
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06           ; Propagate the low addition carry.
02:D7A2   8   8   STA $06
02:D7A4   8   8   REP #$20
```

### 02:D7A6

Integrate vertical velocity.

```asm
; Source    M   X   Instruction       Interpretation
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract the signed 8.8 velocity starting at the Y fraction.
02:D7AB  16   8   STA $07
02:D7AD  16   8   SEP #$20
```

### 02:D7AF

Extend the sign into Y high.

```asm
; Source    M   X   Instruction       Interpretation
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9      ; Use the high velocity sign without overwriting carry.
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000         ; Propagate the borrow before restoring status.
02:D7BE   8   8   STA $09
02:D7C0   8   8   PLP
```

### 02:D7C1

Return to the motion phase.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; The velocity reversal affects subsequent calls, not the integration already completed.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/bosses/encounters/X3-PressDisposer.md`
- `docs/parity/native-code/x3/x3-service-04be4f.md`
- `XSharp.Bosses.X3/Controllers/PressDisposerControl.cs`
- `XSharp.Bosses.X3/PressDisposer.cs`
- `XSharp/Engine/World/LayoutMapChanges.cs`
- `XSharp.Tests/PressDisposerTests.cs`
- `XSharpShared/Math/Fixed/Geometry/Vector.cs`
- `XSharpShared/Math/Fixed/FixedSingle.cs`

## Open questions

- The comparison covers address selection, cell counts and update conditions. It excludes asset content, display output and runtime scheduling. The transfer writer and resource data are outside scope.
- The stage scene byte at $7E:ECAF is a runtime lookup. XSharp isolates a placed scene when changing a local cell. Effects on other placements of the same native scene are unresolved.
- There is a static difference before closure. At $13:D01B, complementing each velocity word gives -v-1 in native subpixels. PressDisposerControl.Advance negates TipVelocity, and the Vector and FixedSingle operators calculate -v. For an equal starting step, the return displacement differs by one subpixel per component per call. This can affect the threshold at X = 216. Actual divergence and its timing have not been measured.
- PressDisposer.OnDying closes an open tether explicitly. The native invalid-owner exit examined here selects teardown without a direct call to $13:CFE6. Other room cleanup could replace those cells. The reviewed PressDisposerTests exercise phase changes but do not settle this map-reset question.

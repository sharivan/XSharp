# X2 — Restoring the default IRQ target after two opening phases or a skip

Entry `$00:885B` at file offset `$00085B` in the unheadered image. This far wrapper calls the short body at $00:885F and returns by RTL. Under DBR=$06 it restores the low word of the copied jump, stores $81 in the interrupt shadow, writes $81 to NMITIMEN and only then sets I. The documented $7E:23C0 loop is the destination if the default jump is taken. This review concerns the callers and sequencing. A first long call at $07:8214 completes a three-state sequence and registers a new task. A second at $07:816E follows the $6C actor signal and a 126-visit delay. A Start edge can instead reach the near body directly and replace the task stack. The normal callers have D=0, DBR=$06, M8/X8 and decimal mode clear.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| WRAM | $1FF4 | 2 | Only the address part of the JML operand. The opcode and bank stay intact. | `00:8861`, `00:8864` |
| WRAM | $00C3 | 1 | NMITIMEN shadow written before the hardware helper. | `00:886B`, `00:886E`, `07:8218` |
| WRAM | $0A58 | 3 | Transform arguments incremented independently by 2, 6 and 1 in states zero and one. | `07:8010`, `07:8015`, `07:801A`, `07:8179`, `07:8182`, `07:818B`, `07:8201` |
| WRAM | $0A5B | 1 | Fourth byte saturating at $90 during state zero. | `07:8020`, `07:8233`, `07:8239` |
| WRAM | $0A5C | 1 | State 0 to 1 on underflow, 1 to 2 on simultaneous zero. | `07:801D`, `07:8194`, `07:81F1`, `07:8208` |
| WRAM | $0A5D | 1 | Eight remaining accepted calls once state two begins. | `07:8205`, `07:820C` |
| WRAM | $0A5E | 1 | Gate tested both at dispatch and after the upload wait. | `07:80CA`, `07:818F`, `07:80FB`, `07:8229` |
| WRAM | $09E8 | 8 | Two consecutive four-byte accumulators. The first changes by a positive long constant. The second integrates the changing long step. | `07:81B1`, `07:81BA`, `07:81C5`, `07:81CF` |
| Long WRAM | $7F:F100 | 4 | Little-endian increment initialized to $611, then reduced by $20 per state-zero update. | `07:8025`, `07:802B`, `07:8031`, `07:81DA`, `07:81E5`, `07:81EB` |
| WRAM | $1FDB | 1 | Upload request incremented before the dispatcher. Expiry explicitly clears it. | `07:80E8`, `07:80F6`, `07:8211` |
| Task one | $0040 | 4 | State 1, delay 1, then entry word $931A written by the $81AC task registration call. | `07:821E`, `07:8221`, `07:8223` |
| WRAM | $0A5F | 1 | Independent post-signal wait. | `07:814F`, `07:8156` |
| D=0 | +$38 | 5 | No skip leaves 0,4,4,0,0 after completion. Skip forces 2,0,0,0,0. | `07:815B`, `07:8160`, `07:8165`, `07:8168`, `07:816B`, `00:884D`, `00:884F`, `00:8851`, `00:8853`, `00:8855` |
| D=0 | +$AD | 1 | Start edge mask $10. | `00:8837`, `00:8839` |
| DBR=$06 | $8067 | 2 | First task stack initializer. | `00:8845`, `00:8848` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:8862` | `C0 23` | `7E` | `7E:23C0` | `00:8861` | Restored low word points to the default copied IRQ loop with the boot bank retained. |
| `07:819C` | `A2 81` | `07` | `07:81A2` | `07:8199` | Apply the signed step and change the three parameters. |
| `07:819E` | `F5 81` | `07` | `07:81F5` | `07:8199` | Wait for simultaneous zero. |
| `07:81A0` | `0C 82` | `07` | `07:820C` | `07:8199` | Consume the final eight updates. |
| `07:821F` | `1A 93` | `00` | `00:931A` | `07:821E` | Entry word supplied to the scheduler for slot one. |
| `00:885C` | `5F 88` | `00` | `00:885F` | `00:885B` | Add a near return address for the common body. |
| `00:886F` | `7B E4 08` | encoded | `08:E47B` | `00:886E` | Read $00C3, OR $80 and write $4200. This enables NMI and automatic controller reads, with both timer selections clear. |
| `07:80EC` | `8F 81` | `07` | `07:818F` | `07:80EB` | Advance the three-state sequence once. |
| `07:80EF` | `F4 8D 00` | encoded | `00:8DF4` | `07:80EE` | Commit the three pairs of integer scroll values. |
| `07:80F3` | `32 88 00` | encoded | `00:8832` | `07:80F2` | Wait once and allow Start to abandon the sequence. |
| `07:81A3` | `73 81` | `07` | `07:8173` | `07:81A2` | Advance all three transform parameters. |
| `07:81A6` | `2D 82` | `07` | `07:822D` | `07:81A5` | Raise the fourth parameter by four, saturating at $90. |
| `07:81F6` | `73 81` | `07` | `07:8173` | `07:81F5` | Keep advancing until the tested OR is zero. |
| `07:8215` | `5B 88 00` | encoded | `00:885B` | `07:8214` | First far call restores the default target. |
| `07:8219` | `7B E4 08` | encoded | `08:E47B` | `07:8218` | Write $81 to $4200 again through the common helper. |
| `07:8224` | `AC 81 00` | encoded | `00:81AC` | `07:8223` | Register the word entry and set state and delay to one. |
| `07:8153` | `32 88 00` | encoded | `00:8832` | `07:8152` | Allow Start to escape on every visit. |
| `07:816F` | `5B 88 00` | encoded | `00:885B` | `07:816E` | Second far call. This path does not register the task again. |
| `00:883E` | `83 88` | `00` | `00:8883` | `00:883D` | Queue ($F1,0), set the task selector and clear four nested bytes. |
| `00:8841` | `5F 88` | `00` | `00:885F` | `00:8840` | Restore the IRQ configuration through the near body. |
| `00:8858` | `1D 88` | `00` | `00:881D` | `00:8857` | Continue at task selection with no return through the old call chain. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:885B

Far entry. The caller has a bank byte on the stack.

```asm
; Source    M   X   Instruction       Interpretation
00:885B   8   8   JSR $885F         ; Add a near return address for the common body.
00:885E   8   8   RTL               ; Return to bank $07 after that body consumes its own address.
```

### 00:885F

Shared short body from x2-service-07d081. All data operands are absolute. D and the index widths are preserved.

```asm
; Source    M   X   Instruction       Interpretation
00:885F   8   8   REP #$20          ; Force word A independent of entry M.
00:8861  16   8   LDA #$23C0        ; The bank byte at $1FF6 remains $7E for a normal boot.
00:8864  16   8   STA $1FF4         ; Replace only the two destination address bytes.
00:8867  16   8   SEP #$20          ; Force M8. B now contains $23.
00:8869   8   8   LDA #$81
00:886B   8   8   STA $00C3         ; Set the shadow before touching hardware.
00:886E   8   8   JSL $08E47B       ; Read $00C3, OR $80 and write $4200. This enables NMI and automatic controller reads, with both timer selections clear.
00:8872   8   8   SEI               ; Mask CPU IRQ acceptance after the hardware store.
00:8873   8   8   RTS               ; A=$81 with N set and Z clear. C and V survive. X and Y do not change.
```

### 07:800E

Initial conditions for the earlier call. The following vector patch is covered in x2-service-7e23c0.

```asm
; Source    M   X   Instruction       Interpretation
07:800E   8   8   LDA #$68
07:8010   8   8   STA $0A58         ; Start the first of three independent byte accumulators.
07:8013   8   8   LDA #$38
07:8015   8   8   STA $0A59
07:8018   8   8   LDA #$B4
07:801A   8   8   STA $0A5A         ; Its third companion starts at $B4.
07:801D   8   8   STZ $0A5C         ; Select the first handler.
07:8020   8   8   STZ $0A5B         ; Clear the fourth transform parameter.
07:8023   8   8   LDA #$11
07:8025   8   8   STA $7FF100       ; Low byte of the initial $00000611 increment.
07:8029   8   8   LDA #$06
07:802B   8   8   STA $7FF101
07:802F   8   8   LDA #$00
07:8031   8   8   STA $7FF102       ; Write zero to the high byte. The first four bytes now hold $00000611.
```

### 07:80C8

Admission gate set after the opening setup.

```asm
; Source    M   X   Instruction       Interpretation
07:80C8   8   8   LDA #$01
07:80CA   8   8   STA $0A5E         ; Enable the phase updates.
```

### 07:80E8

Call point after the transform work. The later actor path is covered in x2-actor-6c.

```asm
; Source    M   X   Instruction       Interpretation
07:80E8   8   8   INC $1FDB         ; Post an upload request for the interrupt path.
07:80EB   8   8   JSR $818F         ; Advance the three-state sequence once.
07:80EE   8   8   JSL $008DF4       ; Commit the three pairs of integer scroll values.
07:80F2   8   8   JSL $008832       ; Wait once and allow Start to abandon the sequence.
07:80F6   8   8   LDA $1FDB
07:80F9   8   8   BNE $07:80F2      ; Repeat the wait until the request clears.
07:80FB   8   8   LDA $0A5E
07:80FE   8   8   BNE $07:80CD      ; An active sequence goes back for the next transform.
```

### 07:818F

Dispatch on a compact index. The ROM has no range check here.

```asm
; Source    M   X   Instruction       Interpretation
07:818F   8   8   LDA $0A5E         ; Zero disables the update.
07:8192   8   8   BEQ $07:81F4
07:8194   8   8   LDA $0A5C
07:8197   8   8   ASL A
07:8198   8   8   TAX               ; Form a doubled index.
07:8199   8   8   JMP ($819C,X)     ; Select one of the three program-bank words.
```

### 07:8173

Shared update for the first two states.

```asm
; Source    M   X   Instruction       Interpretation
07:8173   8   8   CLC               ; Independent additions each start with clear carry.
07:8174   8   8   LDA $0A58
07:8177   8   8   ADC #$02          ; First increment is two modulo 256.
07:8179   8   8   STA $0A58
07:817C   8   8   CLC
07:817D   8   8   LDA $0A59
07:8180   8   8   ADC #$06          ; Second increment is six.
07:8182   8   8   STA $0A59
07:8185   8   8   CLC
07:8186   8   8   LDA $0A5A
07:8189   8   8   ADC #$01          ; Third increment is one.
07:818B   8   8   STA $0A5A
07:818E   8   8   RTS
```

### 07:81A2

State zero. The signed transition tests the third byte of the updated increment.

```asm
; Source    M   X   Instruction       Interpretation
07:81A2   8   8   JSR $8173         ; Advance all three transform parameters.
07:81A5   8   8   JSR $822D         ; Raise the fourth parameter by four, saturating at $90.
07:81A8   8   8   REP #$20
07:81AA  16   8   CLC
07:81AB  16   8   LDA $09E8
07:81AE  16   8   ADC #$FEFB        ; Add $0000FEFB to the first long accumulator, propagating carry into its high word.
07:81B1  16   8   STA $09E8
07:81B4  16   8   LDA $09EA
07:81B7  16   8   ADC #$0000
07:81BA  16   8   STA $09EA
07:81BD  16   8   CLC
07:81BE  16   8   LDA $7FF100       ; Add the current long increment to the second accumulator.
07:81C2  16   8   ADC $09EC
07:81C5  16   8   STA $09EC
07:81C8  16   8   LDA $7FF102
07:81CC  16   8   ADC $09EE
07:81CF  16   8   STA $09EE
07:81D2  16   8   SEC
07:81D3  16   8   LDA $7FF100
07:81D7  16   8   SBC #$0020        ; Reduce the increment by $20 after using it.
07:81DA  16   8   STA $7FF100
07:81DE  16   8   LDA $7FF102
07:81E2  16   8   SBC #$0000
07:81E5  16   8   STA $7FF102       ; Store the high word with propagated borrow.
07:81E9  16   8   SEP #$20
07:81EB   8   8   LDA $7FF102       ; Read only byte two of the increment. $0611 minus 49 times $20 reaches -15.
07:81EF   8   8   BPL $07:81F4
07:81F1   8   8   INC $0A5C         ; First negative test moves to state one.
07:81F4   8   8   RTS
```

### 07:822D

State-zero fourth parameter.

```asm
; Source    M   X   Instruction       Interpretation
07:822D   8   8   CLC
07:822E   8   8   LDA $0A5B
07:8231   8   8   ADC #$04
07:8233   8   8   CMP #$90          ; Clamp at $90 after 36 updates from zero.
07:8235   8   8   BCC $07:8239
07:8237   8   8   LDA #$90
07:8239   8   8   STA $0A5B
07:823C   8   8   RTS
```

### 07:81F5

State one. All three bytes must wrap together.

```asm
; Source    M   X   Instruction       Interpretation
07:81F5   8   8   JSR $8173         ; Keep advancing until the tested OR is zero.
07:81F8   8   8   LDA $0A58
07:81FB   8   8   ORA $0A59
07:81FE   8   8   ORA $0A5A
07:8201   8   8   BNE $07:820B      ; At visit 75 the bytes are $FE,$FA,$FF. At visit 76 all reach zero.
07:8203   8   8   LDA #$08
07:8205   8   8   STA $0A5D         ; Set the remaining budget to eight.
07:8208   8   8   INC $0A5C         ; First decrement occurs on the next visit.
07:820B   8   8   RTS
```

### 07:820C

State two and its first far return path.

```asm
; Source    M   X   Instruction       Interpretation
07:820C   8   8   DEC $0A5D         ; Predecrement an eight-bit timer.
07:820F   8   8   BNE $07:822C
07:8211   8   8   STZ $1FDB         ; On expiry withdraw the pending transfer.
07:8214   8   8   JSL $00885B       ; First far call restores the default target.
07:8218   8   8   JSL $08E47B       ; Write $81 to $4200 again through the common helper.
07:821C   8   8   REP #$20
07:821E  16   8   LDA #$931A        ; Next task starts at $00:931A.
07:8221  16   8   LDX #$10          ; Slot offset $10 identifies the task record at $0040.
07:8223  16   8   JSL $0081AC       ; Register the word entry and set state and delay to one.
07:8227  16   8   SEP #$20
07:8229   8   8   STZ $0A5E         ; Disable the bank-$07 phase dispatcher.
07:822C   8   8   RTS
```

### 07:814D

Later completion after $0D54 became nonzero. Reuse the actor study for how the signal is produced.

```asm
; Source    M   X   Instruction       Interpretation
07:814D   8   8   LDA #$7E
07:814F   8   8   STA $0A5F         ; Start a separate delay of 126 visits.
07:8152   8   8   JSL $008832       ; Allow Start to escape on every visit.
07:8156   8   8   DEC $0A5F
07:8159   8   8   BNE $07:8152      ; Count the last visit too.
07:815B   8   8   STZ $0038         ; Return to the nested opening selector.
07:815E   8   8   LDA #$04
07:8160   8   8   STA $0039
07:8163   8   8   LDA #$04
07:8165   8   8   STA $003A         ; Both selector bytes now equal four.
07:8168   8   8   STZ $003B
07:816B   8   8   STZ $003C
07:816E   8   8   JSL $00885B       ; Second far call. This path does not register the task again.
07:8172   8   8   RTL
```

### 00:8837

Taken Start edge after the yield in $8832. This direct JSR bypasses the far wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:8837   8   8   LDA $AD
00:8839   8   8   BIT #$10          ; Bit four of the high edge byte.
00:883B   8   8   BEQ $00:885A      ; Clear returns to the sequence through $885A.
00:883D   8   8   JSR $8883         ; Queue ($F1,0), set the task selector and clear four nested bytes.
00:8840   8   8   JSR $885F         ; Restore the IRQ configuration through the near body.
00:8843   8   8   REP #$10
00:8845   8  16   LDX $8067         ; Read the first initial stack word using DBR=$06.
00:8848   8  16   TXS               ; Replace S with $013F, abandoning nested return addresses.
00:8849   8  16   SEP #$10
00:884B   8   8   LDA #$02
00:884D   8   8   STA $38           ; Repeat the selector writes for the new dispatch.
00:884F   8   8   STZ $39
00:8851   8   8   STZ $3A
00:8853   8   8   STZ $3B
00:8855   8   8   STZ $3C
00:8857   8   8   JMP $881D         ; Continue at task selection with no return through the old call chain.
```

### 00:885A

Guard bypass.

```asm
; Source    M   X   Instruction       Interpretation
00:885A   8   8   RTL               ; Return normally with no restoration.
```

## Sources

- `docs/parity/native-code/x2/x2-service-7e23c0.md`
- `docs/parity/native-code/x2/x2-service-07d081.md`
- `docs/parity/native-code/x2/x2-actor-6c.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `docs/parity/native-code/x2/x2-shared-0081bd.md`
- `XSharp.Gameplay.X2/X2NormalNmiWorkPlanner.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Logical/CameraIntro.cs`
- `tools/parity/test_native_relocation.py`
- `tools/parity/test_x2_scene_services.py`

## Open questions

- X2NormalNmiWorkPlanner excludes interrupt entry and vectoring. CameraIntro checks a managed Start condition and hands off to a destination checkpoint. It has no three-state transform or stack replacement. These components do not demonstrate equivalence to this opening path.
- The isolated phase regression starts with the real constants, uses binary arithmetic and drives $07:818F with no intervening writer. The first transition is on visit 49, the second on 76, and task registration on 84. These counts measure admitted calls. Capture actual IRQ, pending $1FDB and scheduler timing before converting them into frame numbers.
- Test the completion delay with the guard intercepted, then the real guard with the yield intercepted. A clear Start bit returns by RTL. A set bit replaces S with $013F and jumps to dispatch. The tests inject no interrupts in the interval between the vector write and SEI. The X3 default target at the same WRAM address has a different body as documented in x2-service-7e23c0.

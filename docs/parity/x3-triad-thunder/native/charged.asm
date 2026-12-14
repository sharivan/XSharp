; Recovered 65C816 code. Review M/X assumptions and indirect tables in logic.json.
; Raw bytes and exact ROM file offsets are retained for every decoded variant.
L_01B167_M8X8: LDX $01          ; A6 01 @ file $00B167
L_01B169_M8X8: JMP ($B16C,X)    ; 7C 6C B1 @ file $00B169
L_01B178_M8X8: LDA #$02         ; A9 02 @ file $00B178
L_01B17A_M8X8: STA $01          ; 85 01 @ file $00B17A
L_01B17C_M8X8: INC $0A55        ; EE 55 0A @ file $00B17C
L_01B17F_M8X8: INC $30          ; E6 30 @ file $00B17F
L_01B181_M8X8: STZ $04          ; 64 04 @ file $00B181
L_01B183_M8X8: STZ $07          ; 64 07 @ file $00B183
L_01B185_M8X8: STZ $39          ; 64 39 @ file $00B185
L_01B187_M8X8: LDA #$48         ; A9 48 @ file $00B187
L_01B189_M8X8: JSL $01802B      ; 22 2B 80 01 @ file $00B189
L_01B18D_M8X8: LDY #$3A         ; A0 3A @ file $00B18D
L_01B18F_M8X8: JSL $00872F      ; 22 2F 87 00 @ file $00B18F
L_01B193_M8X8: LDA #$00         ; A9 00 @ file $00B193
L_01B195_M8X8: JSR $B201        ; 20 01 B2 @ file $00B195
L_01B198_M8X8: LDA #$01         ; A9 01 @ file $00B198
L_01B19A_M8X8: JSR $B201        ; 20 01 B2 @ file $00B19A
L_01B19D_M8X8: LDA #$72         ; A9 72 @ file $00B19D
L_01B19F_M8X8: STA $20          ; 85 20 @ file $00B19F
L_01B1A1_M8X8: LDA #$BA         ; A9 BA @ file $00B1A1
L_01B1A3_M8X8: STA $21          ; 85 21 @ file $00B1A3
L_01B1A5_M8X8: RTL              ; 6B @ file $00B1A5
L_01B1A6_M8X8: LDX $02          ; A6 02 @ file $00B1A6
L_01B1A8_M8X8: JMP ($B1AB,X)    ; 7C AB B1 @ file $00B1A8
L_01B1AF_M8X8: LDA $09DA        ; AD DA 09 @ file $00B1AF
L_01B1B2_M8X8: CMP #$72         ; C9 72 @ file $00B1B2
L_01B1B4_M8X8: BEQ $01B1BF      ; F0 09 @ file $00B1B4
L_01B1B6_M8X8: INC $30          ; E6 30 @ file $00B1B6
L_01B1B8_M8X8: LDA #$0A         ; A9 0A @ file $00B1B8
L_01B1BA_M8X8: STA $01          ; 85 01 @ file $00B1BA
L_01B1BC_M8X8: STZ $02          ; 64 02 @ file $00B1BC
L_01B1BE_M8X8: RTL              ; 6B @ file $00B1BE
L_01B1BF_M8X8: LDA $09E7        ; AD E7 09 @ file $00B1BF
L_01B1C2_M8X8: BIT #$20         ; 89 20 @ file $00B1C2
L_01B1C4_M8X8: BEQ $01B1CA      ; F0 04 @ file $00B1C4
L_01B1C6_M8X8: INC $02          ; E6 02 @ file $00B1C6
L_01B1C8_M8X8: INC $02          ; E6 02 @ file $00B1C8
L_01B1CA_M8X8: RTL              ; 6B @ file $00B1CA
L_01B1CB_M8X8: REP #$20         ; C2 20 @ file $00B1CB
L_01B1CD_M16X8: LDA $1E5D        ; AD 5D 1E @ file $00B1CD
L_01B1D0_M16X8: CLC              ; 18 @ file $00B1D0
L_01B1D1_M16X8: ADC #$0080       ; 69 80 00 @ file $00B1D1
L_01B1D4_M16X8: STA $05          ; 85 05 @ file $00B1D4
L_01B1D6_M16X8: LDA $1E60        ; AD 60 1E @ file $00B1D6
L_01B1D9_M16X8: CLC              ; 18 @ file $00B1D9
L_01B1DA_M16X8: ADC #$0070       ; 69 70 00 @ file $00B1DA
L_01B1DD_M16X8: STA $08          ; 85 08 @ file $00B1DD
L_01B1DF_M16X8: SEP #$20         ; E2 20 @ file $00B1DF
L_01B1E1_M8X8: LDA #$01         ; A9 01 @ file $00B1E1
L_01B1E3_M8X8: STA $0E          ; 85 0E @ file $00B1E3
L_01B1E5_M8X8: LDA $09DA        ; AD DA 09 @ file $00B1E5
L_01B1E8_M8X8: CMP #$72         ; C9 72 @ file $00B1E8
L_01B1EA_M8X8: BNE $01B1B6      ; D0 CA @ file $00B1EA
L_01B1EC_M8X8: STZ $30          ; 64 30 @ file $00B1EC
L_01B1EE_M8X8: LDA $39          ; A5 39 @ file $00B1EE
L_01B1F0_M8X8: AND #$07         ; 29 07 @ file $00B1F0
L_01B1F2_M8X8: BNE $01B1FE      ; D0 0A @ file $00B1F2
L_01B1F4_M8X8: LDA #$06         ; A9 06 @ file $00B1F4
L_01B1F6_M8X8: LDX #$03         ; A2 03 @ file $00B1F6
L_01B1F8_M8X8: LDY #$01         ; A0 01 @ file $00B1F8
L_01B1FA_M8X8: JSL $04D5A2      ; 22 A2 D5 04 @ file $00B1FA
L_01B1FE_M8X8: INC $39          ; E6 39 @ file $00B1FE
L_01B200_M8X8: RTL              ; 6B @ file $00B200
L_01B413_M8X8: LDA #$4A         ; A9 4A @ file $00B413
L_01B415_M8X8: JSL $01802B      ; 22 2B 80 01 @ file $00B415
L_01B419_M8X8: DEC $0A0D        ; CE 0D 0A @ file $00B419
L_01B41C_M8X8: DEC $0A55        ; CE 55 0A @ file $00B41C
L_01B41F_M8X8: JML $02D933      ; 5C 33 D9 02 @ file $00B41F
L_02D933_M8X8: REP #$20         ; C2 20 @ file $015933
L_02D935_M16X8: STZ $00          ; 64 00 @ file $015935
L_02D937_M16X8: STZ $02          ; 64 02 @ file $015937
L_02D939_M16X8: STZ $0E          ; 64 0E @ file $015939
L_02D93B_M16X8: STZ $2C          ; 64 2C @ file $01593B
L_02D93D_M16X8: SEP #$20         ; E2 20 @ file $01593D
L_02D93F_M8X8: RTL              ; 6B @ file $01593F

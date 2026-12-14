; Recovered 65C816 code. Review M/X assumptions and indirect tables in logic.json.
; Raw bytes and exact ROM file offsets are retained for every decoded variant.
L_8280B4_M8X8: REP #$20         ; C2 20 @ file $0100B4
L_8280B6_M16X8: SEC              ; 38 @ file $0100B6
L_8280B7_M16X8: LDA $05          ; A5 05 @ file $0100B7
L_8280B9_M16X8: SBC $1E4D        ; ED 4D 1E @ file $0100B9
L_8280BC_M16X8: CLC              ; 18 @ file $0100BC
L_8280BD_M16X8: ADC #$0020       ; 69 20 00 @ file $0100BD
L_8280C0_M16X8: CMP #$0140       ; C9 40 01 @ file $0100C0
L_8280C3_M16X8: BCS $8280D4      ; B0 0F @ file $0100C3
L_8280C5_M16X8: SEC              ; 38 @ file $0100C5
L_8280C6_M16X8: LDA $08          ; A5 08 @ file $0100C6
L_8280C8_M16X8: SBC $1E50        ; ED 50 1E @ file $0100C8
L_8280CB_M16X8: CLC              ; 18 @ file $0100CB
L_8280CC_M16X8: ADC #$0010       ; 69 10 00 @ file $0100CC
L_8280CF_M16X8: CMP #$0100       ; C9 00 01 @ file $0100CF
L_8280D2_M16X8: BCC $8280D9      ; 90 05 @ file $0100D2
L_8280D4_M16X8: SEP #$20         ; E2 20 @ file $0100D4
L_8280D6_M8X8: STZ $0E          ; 64 0E @ file $0100D6
L_8280D8_M8X8: RTL              ; 6B @ file $0100D8
L_8280D9_M16X8: SEP #$20         ; E2 20 @ file $0100D9
L_8280DB_M8X8: LDA #$81         ; A9 81 @ file $0100DB
L_8280DD_M8X8: STA $0E          ; 85 0E @ file $0100DD
L_8280DF_M8X8: SEP #$30         ; E2 30 @ file $0100DF
L_8280E1_M8X8: LDX $12          ; A6 12 @ file $0100E1
L_8280E3_M8X8: BPL $8280E7      ; 10 02 @ file $0100E3
L_8280E5_M8X8: LDX #$0A         ; A2 0A @ file $0100E5
L_8280E7_M8X8: JMP ($80EA,X)    ; 7C EA 80 @ file $0100E7
L_828398_M8X8: REP #$20         ; C2 20 @ file $010398
L_82839A_M16X8: STZ $00          ; 64 00 @ file $01039A
L_82839C_M16X8: STZ $02          ; 64 02 @ file $01039C
L_82839E_M16X8: STZ $0E          ; 64 0E @ file $01039E
L_8283A0_M16X8: SEP #$20         ; E2 20 @ file $0103A0
L_8283A2_M8X8: RTL              ; 6B @ file $0103A2
L_878236_M8X8: LDX $01          ; A6 01 @ file $038236
L_878238_M8X8: JMP ($823B,X)    ; 7C 3B 82 @ file $038238
L_878241_M8X8: STZ $12          ; 64 12 @ file $038241
L_878243_M8X8: LDA #$02         ; A9 02 @ file $038243
L_878245_M8X8: STA $18          ; 85 18 @ file $038245
L_878247_M8X8: LDA #$44         ; A9 44 @ file $038247
L_878249_M8X8: STA $16          ; 85 16 @ file $038249
L_87824B_M8X8: LDX $0B          ; A6 0B @ file $03824B
L_87824D_M8X8: LDA $BDD7,X      ; BD D7 BD @ file $03824D
L_878250_M8X8: JSL $848F07      ; 22 07 8F 84 @ file $038250
L_878254_M8X8: INC $1F31        ; EE 31 1F @ file $038254
L_878257_M8X8: LDA $0B          ; A5 0B @ file $038257
L_878259_M8X8: BNE $878276      ; D0 1B @ file $038259
L_87825B_M8X8: LDA #$02         ; A9 02 @ file $03825B
L_87825D_M8X8: STA $01          ; 85 01 @ file $03825D
L_87825F_M8X8: REP #$20         ; C2 20 @ file $03825F
L_878261_M16X8: LDA #$00A0       ; A9 A0 00 @ file $038261
L_878264_M16X8: STA $1C          ; 85 1C @ file $038264
L_878266_M16X8: STZ $1A          ; 64 1A @ file $038266
L_878268_M16X8: SEP #$20         ; E2 20 @ file $038268
L_87826A_M8X8: LDA #$10         ; A9 10 @ file $03826A
L_87826C_M8X8: STA $1E          ; 85 1E @ file $03826C
L_87826E_M8X8: LDA #$1E         ; A9 1E @ file $03826E
L_878270_M8X8: STA $1F          ; 85 1F @ file $038270
L_878272_M8X8: JML $8280B4      ; 5C B4 80 82 @ file $038272
L_878276_M8X8: LDA #$04         ; A9 04 @ file $038276
L_878278_M8X8: STA $01          ; 85 01 @ file $038278
L_87827A_M8X8: JSL $849086      ; 22 86 90 84 @ file $03827A
L_87827E_M8X8: AND #$0E         ; 29 0E @ file $03827E
L_878280_M8X8: TAX              ; AA @ file $038280
L_878281_M8X8: LDA $11          ; A5 11 @ file $038281
L_878283_M8X8: ASL A            ; 0A @ file $038283
L_878284_M8X8: ASL A            ; 0A @ file $038284
L_878285_M8X8: REP #$20         ; C2 20 @ file $038285
L_878287_M16X8: LDA $BDDA,X      ; BD DA BD @ file $038287
L_87828A_M16X8: BCS $878290      ; B0 04 @ file $03828A
L_87828C_M16X8: EOR #$FFFF       ; 49 FF FF @ file $03828C
L_87828F_M16X8: INC A            ; 1A @ file $03828F
L_878290_M16X8: STA $1A          ; 85 1A @ file $038290
L_878292_M16X8: JSL $849086      ; 22 86 90 84 @ file $038292
L_878296_M16X8: AND #$000E       ; 29 0E 00 @ file $038296
L_878299_M16X8: TAX              ; AA @ file $038299
L_87829A_M16X8: LDA $BDEA,X      ; BD EA BD @ file $03829A
L_87829D_M16X8: STA $1C          ; 85 1C @ file $03829D
L_87829F_M16X8: SEP #$20         ; E2 20 @ file $03829F
L_8782A1_M8X8: LDA #$30         ; A9 30 @ file $0382A1
L_8782A3_M8X8: STA $1E          ; 85 1E @ file $0382A3
L_8782A5_M8X8: JML $8280B4      ; 5C B4 80 82 @ file $0382A5
L_8782A9_M8X8: JSL $848EEA      ; 22 EA 8E 84 @ file $0382A9
L_8782AD_M8X8: DEC $1F          ; C6 1F @ file $0382AD
L_8782AF_M8X8: BNE $8782B8      ; D0 07 @ file $0382AF
L_8782B1_M8X8: DEC $1F31        ; CE 31 1F @ file $0382B1
L_8782B4_M8X8: JML $828398      ; 5C 98 83 82 @ file $0382B4
L_8782B8_M8X8: JSL $8281E8      ; 22 E8 81 82 @ file $0382B8
L_8782BC_M8X8: JSL $8280B4      ; 22 B4 80 82 @ file $0382BC
L_8782C0_M8X8: LDA $0E          ; A5 0E @ file $0382C0
L_8782C2_M8X8: BNE $8782CB      ; D0 07 @ file $0382C2
L_8782C4_M8X8: DEC $1F31        ; CE 31 1F @ file $0382C4
L_8782C7_M8X8: JML $828398      ; 5C 98 83 82 @ file $0382C7
L_8782CB_M8X8: RTL              ; 6B @ file $0382CB

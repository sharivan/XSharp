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
L_8283A3_M8X8: REP #$20         ; C2 20 @ file $0103A3
L_8283A5_M16X8: STZ $00          ; 64 00 @ file $0103A5
L_8283A7_M16X8: STZ $02          ; 64 02 @ file $0103A7
L_8283A9_M16X8: STZ $0E          ; 64 0E @ file $0103A9
L_8283AB_M16X8: STZ $2C          ; 64 2C @ file $0103AB
L_8283AD_M16X8: SEP #$20         ; E2 20 @ file $0103AD
L_8283AF_M8X8: RTL              ; 6B @ file $0103AF
L_83A1DB_M8X8: LDX $01          ; A6 01 @ file $01A1DB
L_83A1DD_M8X8: JMP ($A1E0,X)    ; 7C E0 A1 @ file $01A1DD
L_83A1EA_M8X8: LDA #$02         ; A9 02 @ file $01A1EA
L_83A1EC_M8X8: STA $01          ; 85 01 @ file $01A1EC
L_83A1EE_M8X8: INC $0C25        ; EE 25 0C @ file $01A1EE
L_83A1F1_M8X8: LDA $0BB9        ; AD B9 0B @ file $01A1F1
L_83A1F4_M8X8: AND #$70         ; 29 70 @ file $01A1F4
L_83A1F6_M8X8: ORA #$06         ; 09 06 @ file $01A1F6
L_83A1F8_M8X8: STA $11          ; 85 11 @ file $01A1F8
L_83A1FA_M8X8: STZ $30          ; 64 30 @ file $01A1FA
L_83A1FC_M8X8: STZ $12          ; 64 12 @ file $01A1FC
L_83A1FE_M8X8: LDA #$08         ; A9 08 @ file $01A1FE
L_83A200_M8X8: STA $18          ; 85 18 @ file $01A200
L_83A202_M8X8: LDA #$FF         ; A9 FF @ file $01A202
L_83A204_M8X8: STA $10          ; 85 10 @ file $01A204
L_83A206_M8X8: LDA #$97         ; A9 97 @ file $01A206
L_83A208_M8X8: STA $16          ; 85 16 @ file $01A208
L_83A20A_M8X8: LDA #$0A         ; A9 0A @ file $01A20A
L_83A20C_M8X8: STA $37          ; 85 37 @ file $01A20C
L_83A20E_M8X8: LDA $11          ; A5 11 @ file $01A20E
L_83A210_M8X8: ASL A            ; 0A @ file $01A210
L_83A211_M8X8: ASL A            ; 0A @ file $01A211
L_83A212_M8X8: LDA #$08         ; A9 08 @ file $01A212
L_83A214_M8X8: BCS $83A218      ; B0 02 @ file $01A214
L_83A216_M8X8: LDA #$18         ; A9 18 @ file $01A216
L_83A218_M8X8: CLC              ; 18 @ file $01A218
L_83A219_M8X8: ADC $0B          ; 65 0B @ file $01A219
L_83A21B_M8X8: AND #$1F         ; 29 1F @ file $01A21B
L_83A21D_M8X8: STA $38          ; 85 38 @ file $01A21D
L_83A21F_M8X8: ASL A            ; 0A @ file $01A21F
L_83A220_M8X8: ASL A            ; 0A @ file $01A220
L_83A221_M8X8: TAX              ; AA @ file $01A221
L_83A222_M8X8: REP #$20         ; C2 20 @ file $01A222
L_83A224_M16X8: LDA $EE37,X      ; BD 37 EE @ file $01A224
L_83A227_M16X8: ASL A            ; 0A @ file $01A227
L_83A228_M16X8: ASL A            ; 0A @ file $01A228
L_83A229_M16X8: STA $1A          ; 85 1A @ file $01A229
L_83A22B_M16X8: LDA $EE39,X      ; BD 39 EE @ file $01A22B
L_83A22E_M16X8: ASL A            ; 0A @ file $01A22E
L_83A22F_M16X8: ASL A            ; 0A @ file $01A22F
L_83A230_M16X8: STA $1C          ; 85 1C @ file $01A230
L_83A232_M16X8: LDA #$C01C       ; A9 1C C0 @ file $01A232
L_83A235_M16X8: STA $20          ; 85 20 @ file $01A235
L_83A237_M16X8: LDA #$ADA7       ; A9 A7 AD @ file $01A237
L_83A23A_M16X8: STA $31          ; 85 31 @ file $01A23A
L_83A23C_M16X8: LDA $0BAD        ; AD AD 0B @ file $01A23C
L_83A23F_M16X8: STA $05          ; 85 05 @ file $01A23F
L_83A241_M16X8: STA $28          ; 85 28 @ file $01A241
L_83A243_M16X8: STA $2A          ; 85 2A @ file $01A243
L_83A245_M16X8: STA $2D          ; 85 2D @ file $01A245
L_83A247_M16X8: LDA $0BB0        ; AD B0 0B @ file $01A247
L_83A24A_M16X8: STA $08          ; 85 08 @ file $01A24A
L_83A24C_M16X8: STA $3A          ; 85 3A @ file $01A24C
L_83A24E_M16X8: STA $3C          ; 85 3C @ file $01A24E
L_83A250_M16X8: STA $3E          ; 85 3E @ file $01A250
L_83A252_M16X8: SEP #$20         ; E2 20 @ file $01A252
L_83A254_M8X8: LDA #$00         ; A9 00 @ file $01A254
L_83A256_M8X8: JSL $848F07      ; 22 07 8F 84 @ file $01A256
L_83A25A_M8X8: LDA $0B          ; A5 0B @ file $01A25A
L_83A25C_M8X8: BNE $83A29C      ; D0 3E @ file $01A25C
L_83A25E_M8X8: JSL $848FCA      ; 22 CA 8F 84 @ file $01A25E
L_83A262_M8X8: LDA #$0C         ; A9 0C @ file $01A262
L_83A264_M8X8: STA $18          ; 85 18 @ file $01A264
L_83A266_M8X8: LDA $17          ; A5 17 @ file $01A266
L_83A268_M8X8: PHA              ; 48 @ file $01A268
L_83A269_M8X8: CLC              ; 18 @ file $01A269
L_83A26A_M8X8: ADC #$08         ; 69 08 @ file $01A26A
L_83A26C_M8X8: ORA #$80         ; 09 80 @ file $01A26C
L_83A26E_M8X8: STA $17          ; 85 17 @ file $01A26E
L_83A270_M8X8: JSL $848FCA      ; 22 CA 8F 84 @ file $01A270
L_83A274_M8X8: LDA #$08         ; A9 08 @ file $01A274
L_83A276_M8X8: STA $18          ; 85 18 @ file $01A276
L_83A278_M8X8: PLA              ; 68 @ file $01A278
L_83A279_M8X8: STA $17          ; 85 17 @ file $01A279
L_83A27B_M8X8: LDA #$18         ; A9 18 @ file $01A27B
L_83A27D_M8X8: STA $39          ; 85 39 @ file $01A27D
L_83A27F_M8X8: JSL $82833E      ; 22 3E 83 82 @ file $01A27F
L_83A283_M8X8: BNE $83A29C      ; D0 17 @ file $01A283
L_83A285_M8X8: INC $0BDD        ; EE DD 0B @ file $01A285
L_83A288_M8X8: INC $0000,X      ; FE 00 00 @ file $01A288
L_83A28B_M8X8: LDA #$16         ; A9 16 @ file $01A28B
L_83A28D_M8X8: STA $000A,X      ; 9D 0A 00 @ file $01A28D
L_83A290_M8X8: LDA $39          ; A5 39 @ file $01A290
L_83A292_M8X8: STA $000B,X      ; 9D 0B 00 @ file $01A292
L_83A295_M8X8: SEC              ; 38 @ file $01A295
L_83A296_M8X8: SBC #$08         ; E9 08 @ file $01A296
L_83A298_M8X8: STA $39          ; 85 39 @ file $01A298
L_83A29A_M8X8: BNE $83A27F      ; D0 E3 @ file $01A29A
L_83A29C_M8X8: JSL $8282ED      ; 22 ED 82 82 @ file $01A29C
L_83A2A0_M8X8: BNE $83A2B5      ; D0 13 @ file $01A2A0
L_83A2A2_M8X8: INC $0000,X      ; FE 00 00 @ file $01A2A2
L_83A2A5_M8X8: LDA #$03         ; A9 03 @ file $01A2A5
L_83A2A7_M8X8: STA $000A,X      ; 9D 0A 00 @ file $01A2A7
L_83A2AA_M8X8: LDA $11          ; A5 11 @ file $01A2AA
L_83A2AC_M8X8: STA $0011,X      ; 9D 11 00 @ file $01A2AC
L_83A2AF_M8X8: REP #$20         ; C2 20 @ file $01A2AF
L_83A2B1_M16X8: TDC              ; 7B @ file $01A2B1
L_83A2B2_M16X8: STA $000C,X      ; 9D 0C 00 @ file $01A2B2
L_83A2B5_M16X8: SEP #$30         ; E2 30 @ file $01A2B5
L_83A2B5_M8X8: SEP #$30         ; E2 30 @ file $01A2B5
L_83A2B7_M8X8: JML $8280B4      ; 5C B4 80 82 @ file $01A2B7
L_83A2BB_M8X8: STZ $30          ; 64 30 @ file $01A2BB
L_83A2BD_M8X8: LDA #$02         ; A9 02 @ file $01A2BD
L_83A2BF_M8X8: STA $01          ; 85 01 @ file $01A2BF
L_83A2C1_M8X8: LDX $02          ; A6 02 @ file $01A2C1
L_83A2C3_M8X8: JSR ($A347,X)    ; FC 47 A3 @ file $01A2C3
L_83A2C6_M8X8: REP #$20         ; C2 20 @ file $01A2C6
L_83A2C8_M16X8: LDA $2A          ; A5 2A @ file $01A2C8
L_83A2CA_M16X8: STA $2D          ; 85 2D @ file $01A2CA
L_83A2CC_M16X8: LDA $28          ; A5 28 @ file $01A2CC
L_83A2CE_M16X8: STA $2A          ; 85 2A @ file $01A2CE
L_83A2D0_M16X8: LDA $22          ; A5 22 @ file $01A2D0
L_83A2D2_M16X8: STA $28          ; 85 28 @ file $01A2D2
L_83A2D4_M16X8: LDA $3C          ; A5 3C @ file $01A2D4
L_83A2D6_M16X8: STA $3E          ; 85 3E @ file $01A2D6
L_83A2D8_M16X8: LDA $3A          ; A5 3A @ file $01A2D8
L_83A2DA_M16X8: STA $3C          ; 85 3C @ file $01A2DA
L_83A2DC_M16X8: LDA $24          ; A5 24 @ file $01A2DC
L_83A2DE_M16X8: STA $3A          ; 85 3A @ file $01A2DE
L_83A2E0_M16X8: SEP #$20         ; E2 20 @ file $01A2E0
L_83A2E2_M8X8: JSL $82806E      ; 22 6E 80 82 @ file $01A2E2
L_83A2E6_M8X8: BCC $83A2F2      ; 90 0A @ file $01A2E6
L_83A2E8_M8X8: DEC $0BDD        ; CE DD 0B @ file $01A2E8
L_83A2EB_M8X8: DEC $0C25        ; CE 25 0C @ file $01A2EB
L_83A2EE_M8X8: JML $8283A3      ; 5C A3 83 82 @ file $01A2EE
L_83A2F2_M8X8: LDA $0B          ; A5 0B @ file $01A2F2
L_83A2F4_M8X8: BEQ $83A31E      ; F0 28 @ file $01A2F4
L_83A2F6_M8X8: REP #$10         ; C2 10 @ file $01A2F6
L_83A2F8_M8X16: LDX #$1228       ; A2 28 12 @ file $01A2F8
L_83A2FB_M8X16: LDA $0000,X      ; BD 00 00 @ file $01A2FB
L_83A2FE_M8X16: BEQ $83A30B      ; F0 0B @ file $01A2FE
L_83A300_M8X16: LDA $000A,X      ; BD 0A 00 @ file $01A300
L_83A303_M8X16: CMP #$16         ; C9 16 @ file $01A303
L_83A305_M8X16: BNE $83A30B      ; D0 04 @ file $01A305
L_83A307_M8X16: LDA $0B          ; A5 0B @ file $01A307
L_83A309_M8X16: BEQ $83A31C      ; F0 11 @ file $01A309
L_83A30B_M8X16: REP #$20         ; C2 20 @ file $01A30B
L_83A30D_M16X16: TXA              ; 8A @ file $01A30D
L_83A30E_M16X16: CLC              ; 18 @ file $01A30E
L_83A30F_M16X16: ADC #$0040       ; 69 40 00 @ file $01A30F
L_83A312_M16X16: TAX              ; AA @ file $01A312
L_83A313_M16X16: SEP #$20         ; E2 20 @ file $01A313
L_83A315_M8X16: CPX #$1428       ; E0 28 14 @ file $01A315
L_83A318_M8X16: BCC $83A2FB      ; 90 E1 @ file $01A318
L_83A31A_M8X16: STZ $0B          ; 64 0B @ file $01A31A
L_83A31C_M8X16: SEP #$30         ; E2 30 @ file $01A31C
L_83A31E_M8X8: JSL $848EEA      ; 22 EA 8E 84 @ file $01A31E
L_83A322_M8X8: LDA $0B          ; A5 0B @ file $01A322
L_83A324_M8X8: BNE $83A343      ; D0 1D @ file $01A324
L_83A326_M8X8: JSL $848FCA      ; 22 CA 8F 84 @ file $01A326
L_83A32A_M8X8: LDA #$0C         ; A9 0C @ file $01A32A
L_83A32C_M8X8: STA $18          ; 85 18 @ file $01A32C
L_83A32E_M8X8: LDA $17          ; A5 17 @ file $01A32E
L_83A330_M8X8: PHA              ; 48 @ file $01A330
L_83A331_M8X8: CLC              ; 18 @ file $01A331
L_83A332_M8X8: ADC #$08         ; 69 08 @ file $01A332
L_83A334_M8X8: ORA #$80         ; 09 80 @ file $01A334
L_83A336_M8X8: STA $17          ; 85 17 @ file $01A336
L_83A338_M8X8: JSL $848FCA      ; 22 CA 8F 84 @ file $01A338
L_83A33C_M8X8: LDA #$08         ; A9 08 @ file $01A33C
L_83A33E_M8X8: STA $18          ; 85 18 @ file $01A33E
L_83A340_M8X8: PLA              ; 68 @ file $01A340
L_83A341_M8X8: STA $17          ; 85 17 @ file $01A341
L_83A343_M8X8: JML $8280B4      ; 5C B4 80 82 @ file $01A343
L_83A34D_M8X8: DEC $37          ; C6 37 @ file $01A34D
L_83A34F_M8X8: BNE $83A359      ; D0 08 @ file $01A34F
L_83A351_M8X8: LDA #$02         ; A9 02 @ file $01A351
L_83A353_M8X8: STA $02          ; 85 02 @ file $01A353
L_83A355_M8X8: LDA #$1C         ; A9 1C @ file $01A355
L_83A357_M8X8: STA $37          ; 85 37 @ file $01A357
L_83A359_M8X8: JSL $82820A      ; 22 0A 82 82 @ file $01A359
L_83A35D_M8X8: RTS              ; 60 @ file $01A35D
L_83A35E_M8X8: LDA $38          ; A5 38 @ file $01A35E
L_83A360_M8X8: INC A            ; 1A @ file $01A360
L_83A361_M8X8: AND #$1F         ; 29 1F @ file $01A361
L_83A363_M8X8: STA $38          ; 85 38 @ file $01A363
L_83A365_M8X8: ASL A            ; 0A @ file $01A365
L_83A366_M8X8: ASL A            ; 0A @ file $01A366
L_83A367_M8X8: TAX              ; AA @ file $01A367
L_83A368_M8X8: REP #$20         ; C2 20 @ file $01A368
L_83A36A_M16X8: LDA $EE37,X      ; BD 37 EE @ file $01A36A
L_83A36D_M16X8: ASL A            ; 0A @ file $01A36D
L_83A36E_M16X8: ASL A            ; 0A @ file $01A36E
L_83A36F_M16X8: STA $1A          ; 85 1A @ file $01A36F
L_83A371_M16X8: LDA $EE39,X      ; BD 39 EE @ file $01A371
L_83A374_M16X8: ASL A            ; 0A @ file $01A374
L_83A375_M16X8: ASL A            ; 0A @ file $01A375
L_83A376_M16X8: STA $1C          ; 85 1C @ file $01A376
L_83A378_M16X8: SEP #$20         ; E2 20 @ file $01A378
L_83A37A_M8X8: DEC $37          ; C6 37 @ file $01A37A
L_83A37C_M8X8: BNE $83A382      ; D0 04 @ file $01A37C
L_83A37E_M8X8: LDA #$04         ; A9 04 @ file $01A37E
L_83A380_M8X8: STA $02          ; 85 02 @ file $01A380
L_83A382_M8X8: JSL $82820A      ; 22 0A 82 82 @ file $01A382
L_83A386_M8X8: RTS              ; 60 @ file $01A386
L_83A387_M8X8: DEC $0BDD        ; CE DD 0B @ file $01A387
L_83A38A_M8X8: DEC $0C25        ; CE 25 0C @ file $01A38A
L_83A38D_M8X8: JML $8283A3      ; 5C A3 83 82 @ file $01A38D

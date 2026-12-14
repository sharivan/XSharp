; Recovered 65C816 code. Review M/X assumptions and indirect tables in logic.json.
; Raw bytes and exact ROM file offsets are retained for every decoded variant.
L_01B230_M8X8: LDX $01          ; A6 01 @ file $00B230
L_01B232_M8X8: JMP ($B235,X)    ; 7C 35 B2 @ file $00B232
L_01B241_M8X8: LDA #$02         ; A9 02 @ file $00B241
L_01B243_M8X8: STA $01          ; 85 01 @ file $00B243
L_01B245_M8X8: LDA #$FF         ; A9 FF @ file $00B245
L_01B247_M8X8: STA $10          ; 85 10 @ file $00B247
L_01B249_M8X8: STA $27          ; 85 27 @ file $00B249
L_01B24B_M8X8: STZ $04          ; 64 04 @ file $00B24B
L_01B24D_M8X8: STZ $07          ; 64 07 @ file $00B24D
L_01B24F_M8X8: STZ $18          ; 64 18 @ file $00B24F
L_01B251_M8X8: STZ $12          ; 64 12 @ file $00B251
L_01B253_M8X8: INC $30          ; E6 30 @ file $00B253
L_01B255_M8X8: INC $0A55        ; EE 55 0A @ file $00B255
L_01B258_M8X8: LDA $09E9        ; AD E9 09 @ file $00B258
L_01B25B_M8X8: AND #$30         ; 29 30 @ file $00B25B
L_01B25D_M8X8: ORA #$06         ; 09 06 @ file $00B25D
L_01B25F_M8X8: STA $11          ; 85 11 @ file $00B25F
L_01B261_M8X8: LDA #$0B         ; A9 0B @ file $00B261
L_01B263_M8X8: STA $16          ; 85 16 @ file $00B263
L_01B265_M8X8: LDA #$0A         ; A9 0A @ file $00B265
L_01B267_M8X8: JSL $04B967      ; 22 67 B9 04 @ file $00B267
L_01B26B_M8X8: STZ $2F          ; 64 2F @ file $00B26B
L_01B26D_M8X8: REP #$20         ; C2 20 @ file $00B26D
L_01B26F_M16X8: LDA #$BA76       ; A9 76 BA @ file $00B26F
L_01B272_M16X8: STA $20          ; 85 20 @ file $00B272
L_01B274_M16X8: LDA #$E076       ; A9 76 E0 @ file $00B274
L_01B277_M16X8: STA $31          ; 85 31 @ file $00B277
L_01B279_M16X8: LDA $0B          ; A5 0B @ file $00B279
L_01B27B_M16X8: AND #$00FF       ; 29 FF 00 @ file $00B27B
L_01B27E_M16X8: BNE $01B289      ; D0 09 @ file $00B27E
L_01B280_M16X8: LDA $BA80        ; AD 80 BA @ file $00B280
L_01B283_M16X8: EOR #$FFFF       ; 49 FF FF @ file $00B283
L_01B286_M16X8: INC A            ; 1A @ file $00B286
L_01B287_M16X8: BRA $01B28C      ; 80 03 @ file $00B287
L_01B289_M16X8: LDA $BA80        ; AD 80 BA @ file $00B289
L_01B28C_M16X8: STA $1A          ; 85 1A @ file $00B28C
L_01B28E_M16X8: STA $37          ; 85 37 @ file $00B28E
L_01B290_M16X8: LDA $BA80        ; AD 80 BA @ file $00B290
L_01B293_M16X8: EOR #$FFFF       ; 49 FF FF @ file $00B293
L_01B296_M16X8: INC A            ; 1A @ file $00B296
L_01B297_M16X8: STA $1C          ; 85 1C @ file $00B297
L_01B299_M16X8: RTL              ; 6B @ file $00B299
L_01B29A_M8X8: LDX $02          ; A6 02 @ file $00B29A
L_01B29C_M8X8: JMP ($B29F,X)    ; 7C 9F B2 @ file $00B29C
L_01B2B1_M8X8: REP #$20         ; C2 20 @ file $00B2B1
L_01B2B3_M16X8: LDA $09DD        ; AD DD 09 @ file $00B2B3
L_01B2B6_M16X8: STA $05          ; 85 05 @ file $00B2B6
L_01B2B8_M16X8: STA $22          ; 85 22 @ file $00B2B8
L_01B2BA_M16X8: LDA $09E0        ; AD E0 09 @ file $00B2BA
L_01B2BD_M16X8: CLC              ; 18 @ file $00B2BD
L_01B2BE_M16X8: ADC #$0010       ; 69 10 00 @ file $00B2BE
L_01B2C1_M16X8: STA $08          ; 85 08 @ file $00B2C1
L_01B2C3_M16X8: SEP #$20         ; E2 20 @ file $00B2C3
L_01B2C5_M8X8: LDA $09DA        ; AD DA 09 @ file $00B2C5
L_01B2C8_M8X8: CMP #$72         ; C9 72 @ file $00B2C8
L_01B2CA_M8X8: BEQ $01B2D3      ; F0 07 @ file $00B2CA
L_01B2CC_M8X8: LDA #$0A         ; A9 0A @ file $00B2CC
L_01B2CE_M8X8: STA $01          ; 85 01 @ file $00B2CE
L_01B2D0_M8X8: STZ $02          ; 64 02 @ file $00B2D0
L_01B2D2_M8X8: RTL              ; 6B @ file $00B2D2
L_01B2D3_M8X8: LDA $09E7        ; AD E7 09 @ file $00B2D3
L_01B2D6_M8X8: BIT #$40         ; 89 40 @ file $00B2D6
L_01B2D8_M8X8: BEQ $01B2E8      ; F0 0E @ file $00B2D8
L_01B2DA_M8X8: STZ $30          ; 64 30 @ file $00B2DA
L_01B2DC_M8X8: INC $02          ; E6 02 @ file $00B2DC
L_01B2DE_M8X8: INC $02          ; E6 02 @ file $00B2DE
L_01B2E0_M8X8: JSL $04C0F7      ; 22 F7 C0 04 @ file $00B2E0
L_01B2E4_M8X8: JSL $02D636      ; 22 36 D6 02 @ file $00B2E4
L_01B2E8_M8X8: RTL              ; 6B @ file $00B2E8
L_01B2E9_M8X8: LDA $0E          ; A5 0E @ file $00B2E9
L_01B2EB_M8X8: BEQ $01B2CC      ; F0 DF @ file $00B2EB
L_01B2ED_M8X8: JSL $02D7F3      ; 22 F3 D7 02 @ file $00B2ED
L_01B2F1_M8X8: JSL $04C0F7      ; 22 F7 C0 04 @ file $00B2F1
L_01B2F5_M8X8: LDA $2B          ; A5 2B @ file $00B2F5
L_01B2F7_M8X8: BIT #$08         ; 89 08 @ file $00B2F7
L_01B2F9_M8X8: BNE $01B2CC      ; D0 D1 @ file $00B2F9
L_01B2FB_M8X8: BIT #$03         ; 89 03 @ file $00B2FB
L_01B2FD_M8X8: BNE $01B30B      ; D0 0C @ file $00B2FD
L_01B2FF_M8X8: BIT #$04         ; 89 04 @ file $00B2FF
L_01B301_M8X8: BEQ $01B341      ; F0 3E @ file $00B301
L_01B303_M8X8: JSL $04B94A      ; 22 4A B9 04 @ file $00B303
L_01B307_M8X8: JML $02D636      ; 5C 36 D6 02 @ file $00B307
L_01B30B_M8X8: REP #$20         ; C2 20 @ file $00B30B
L_01B30D_M16X8: LDA $2B          ; A5 2B @ file $00B30D
L_01B30F_M16X8: BIT #$0004       ; 89 04 00 @ file $00B30F
L_01B312_M16X8: BEQ $01B31B      ; F0 07 @ file $00B312
L_01B314_M16X8: LDA $BA80        ; AD 80 BA @ file $00B314
L_01B317_M16X8: STA $1C          ; 85 1C @ file $00B317
L_01B319_M16X8: BRA $01B324      ; 80 09 @ file $00B319
L_01B31B_M16X8: LDA $BA80        ; AD 80 BA @ file $00B31B
L_01B31E_M16X8: EOR #$FFFF       ; 49 FF FF @ file $00B31E
L_01B321_M16X8: INC A            ; 1A @ file $00B321
L_01B322_M16X8: STA $1C          ; 85 1C @ file $00B322
L_01B324_M16X8: LDA $1A          ; A5 1A @ file $00B324
L_01B326_M16X8: EOR #$FFFF       ; 49 FF FF @ file $00B326
L_01B329_M16X8: INC A            ; 1A @ file $00B329
L_01B32A_M16X8: STA $1A          ; 85 1A @ file $00B32A
L_01B32C_M16X8: LDA $2B          ; A5 2B @ file $00B32C
L_01B32E_M16X8: BIT #$0002       ; 89 02 00 @ file $00B32E
L_01B331_M16X8: BEQ $01B33A      ; F0 07 @ file $00B331
L_01B333_M16X8: LDA $05          ; A5 05 @ file $00B333
L_01B335_M16X8: INC A            ; 1A @ file $00B335
L_01B336_M16X8: STA $05          ; 85 05 @ file $00B336
L_01B338_M16X8: BRA $01B36C      ; 80 32 @ file $00B338
L_01B33A_M16X8: LDA $05          ; A5 05 @ file $00B33A
L_01B33C_M16X8: DEC A            ; 3A @ file $00B33C
L_01B33D_M16X8: STA $05          ; 85 05 @ file $00B33D
L_01B33F_M16X8: BRA $01B36C      ; 80 2B @ file $00B33F
L_01B341_M8X8: REP #$20         ; C2 20 @ file $00B341
L_01B343_M16X8: LDA $BA7D        ; AD 7D BA @ file $00B343
L_01B346_M16X8: AND #$00FF       ; 29 FF 00 @ file $00B346
L_01B349_M16X8: STA $0000        ; 8D 00 00 @ file $00B349
L_01B34C_M16X8: BIT $1A          ; 24 1A @ file $00B34C
L_01B34E_M16X8: BPL $01B360      ; 10 10 @ file $00B34E
L_01B350_M16X8: LDA $05          ; A5 05 @ file $00B350
L_01B352_M16X8: CLC              ; 18 @ file $00B352
L_01B353_M16X8: ADC #$0010       ; 69 10 00 @ file $00B353
L_01B356_M16X8: AND #$FFF0       ; 29 F0 FF @ file $00B356
L_01B359_M16X8: SEC              ; 38 @ file $00B359
L_01B35A_M16X8: SBC $0000        ; ED 00 00 @ file $00B35A
L_01B35D_M16X8: DEC A            ; 3A @ file $00B35D
L_01B35E_M16X8: BRA $01B36A      ; 80 0A @ file $00B35E
L_01B360_M16X8: LDA $05          ; A5 05 @ file $00B360
L_01B362_M16X8: AND #$FFF0       ; 29 F0 FF @ file $00B362
L_01B365_M16X8: CLC              ; 18 @ file $00B365
L_01B366_M16X8: ADC $0000        ; 6D 00 00 @ file $00B366
L_01B369_M16X8: INC A            ; 1A @ file $00B369
L_01B36A_M16X8: STA $05          ; 85 05 @ file $00B36A
L_01B36C_M16X8: SEP #$20         ; E2 20 @ file $00B36C
L_01B36E_M8X8: LDA #$04         ; A9 04 @ file $00B36E
L_01B370_M8X8: STA $02          ; 85 02 @ file $00B370
L_01B372_M8X8: JSL $04B94A      ; 22 4A B9 04 @ file $00B372
L_01B376_M8X8: JML $02D636      ; 5C 36 D6 02 @ file $00B376
L_01B37A_M8X8: LDA $0E          ; A5 0E @ file $00B37A
L_01B37C_M8X8: BNE $01B381      ; D0 03 @ file $00B37C
L_01B37E_M8X8: JMP $B2CC        ; 4C CC B2 @ file $00B37E
L_01B381_M8X8: JSL $02D812      ; 22 12 D8 02 @ file $00B381
L_01B385_M8X8: JSL $04C0F7      ; 22 F7 C0 04 @ file $00B385
L_01B389_M8X8: LDA $2B          ; A5 2B @ file $00B389
L_01B38B_M8X8: BIT #$08         ; 89 08 @ file $00B38B
L_01B38D_M8X8: BEQ $01B392      ; F0 03 @ file $00B38D
L_01B38F_M8X8: JMP $B2CC        ; 4C CC B2 @ file $00B38F
L_01B392_M8X8: BIT #$04         ; 89 04 @ file $00B392
L_01B394_M8X8: BEQ $01B398      ; F0 02 @ file $00B394
L_01B396_M8X8: BRA $01B400      ; 80 68 @ file $00B396
L_01B398_M8X8: SEP #$20         ; E2 20 @ file $00B398
L_01B39A_M8X8: LDA $1B          ; A5 1B @ file $00B39A
L_01B39C_M8X8: ASL A            ; 0A @ file $00B39C
L_01B39D_M8X8: EOR #$FF         ; 49 FF @ file $00B39D
L_01B39F_M8X8: INC A            ; 1A @ file $00B39F
L_01B3A0_M8X8: STA $29          ; 85 29 @ file $00B3A0
L_01B3A2_M8X8: LDA $BA7E        ; AD 7E BA @ file $00B3A2
L_01B3A5_M8X8: STA $2A          ; 85 2A @ file $00B3A5
L_01B3A7_M8X8: JSL $04BE4F      ; 22 4F BE 04 @ file $00B3A7
L_01B3AB_M8X8: CMP #$33         ; C9 33 @ file $00B3AB
L_01B3AD_M8X8: BCS $01B404      ; B0 55 @ file $00B3AD
L_01B3AF_M8X8: LDA $2A          ; A5 2A @ file $00B3AF
L_01B3B1_M8X8: EOR #$FF         ; 49 FF @ file $00B3B1
L_01B3B3_M8X8: INC A            ; 1A @ file $00B3B3
L_01B3B4_M8X8: STA $2A          ; 85 2A @ file $00B3B4
L_01B3B6_M8X8: JSL $04BE4F      ; 22 4F BE 04 @ file $00B3B6
L_01B3BA_M8X8: CMP #$33         ; C9 33 @ file $00B3BA
L_01B3BC_M8X8: BCS $01B404      ; B0 46 @ file $00B3BC
L_01B3BE_M8X8: LDA $1D          ; A5 1D @ file $00B3BE
L_01B3C0_M8X8: BPL $01B3C5      ; 10 03 @ file $00B3C0
L_01B3C2_M8X8: JMP $B2CC        ; 4C CC B2 @ file $00B3C2
L_01B3C5_M8X8: REP #$20         ; C2 20 @ file $00B3C5
L_01B3C7_M16X8: LDA $BA7E        ; AD 7E BA @ file $00B3C7
L_01B3CA_M16X8: AND #$00FF       ; 29 FF 00 @ file $00B3CA
L_01B3CD_M16X8: STA $0000        ; 8D 00 00 @ file $00B3CD
L_01B3D0_M16X8: BIT $1C          ; 24 1C @ file $00B3D0
L_01B3D2_M16X8: BMI $01B3E3      ; 30 0F @ file $00B3D2
L_01B3D4_M16X8: LDA $08          ; A5 08 @ file $00B3D4
L_01B3D6_M16X8: CLC              ; 18 @ file $00B3D6
L_01B3D7_M16X8: ADC #$0010       ; 69 10 00 @ file $00B3D7
L_01B3DA_M16X8: AND #$FFF0       ; 29 F0 FF @ file $00B3DA
L_01B3DD_M16X8: SEC              ; 38 @ file $00B3DD
L_01B3DE_M16X8: SBC $0000        ; ED 00 00 @ file $00B3DE
L_01B3E1_M16X8: BRA $01B3F0      ; 80 0D @ file $00B3E1
L_01B3E3_M16X8: LDA $08          ; A5 08 @ file $00B3E3
L_01B3E5_M16X8: SEC              ; 38 @ file $00B3E5
L_01B3E6_M16X8: SBC #$0010       ; E9 10 00 @ file $00B3E6
L_01B3E9_M16X8: AND #$FFF0       ; 29 F0 FF @ file $00B3E9
L_01B3EC_M16X8: CLC              ; 18 @ file $00B3EC
L_01B3ED_M16X8: ADC $0000        ; 6D 00 00 @ file $00B3ED
L_01B3F0_M16X8: STA $08          ; 85 08 @ file $00B3F0
L_01B3F2_M16X8: LDA $37          ; A5 37 @ file $00B3F2
L_01B3F4_M16X8: STA $1A          ; 85 1A @ file $00B3F4
L_01B3F6_M16X8: LDA $1C          ; A5 1C @ file $00B3F6
L_01B3F8_M16X8: EOR #$FFFF       ; 49 FF FF @ file $00B3F8
L_01B3FB_M16X8: INC A            ; 1A @ file $00B3FB
L_01B3FC_M16X8: STA $1C          ; 85 1C @ file $00B3FC
L_01B3FE_M16X8: SEP #$20         ; E2 20 @ file $00B3FE
L_01B400_M8X8: LDA #$02         ; A9 02 @ file $00B400
L_01B402_M8X8: STA $02          ; 85 02 @ file $00B402
L_01B404_M8X8: JSL $04B94A      ; 22 4A B9 04 @ file $00B404
L_01B408_M8X8: JML $02D636      ; 5C 36 D6 02 @ file $00B408
L_01B40C_M8X8: LDA #$0A         ; A9 0A @ file $00B40C
L_01B40E_M8X8: STA $01          ; 85 01 @ file $00B40E
L_01B410_M8X8: STZ $02          ; 64 02 @ file $00B410
L_01B412_M8X8: RTL              ; 6B @ file $00B412
L_01B419_M8X8: DEC $0A0D        ; CE 0D 0A @ file $00B419
L_01B41C_M8X8: DEC $0A55        ; CE 55 0A @ file $00B41C
L_01B41F_M8X8: JML $02D933      ; 5C 33 D9 02 @ file $00B41F
L_02D636_M8X8: REP #$20         ; C2 20 @ file $015636
L_02D638_M16X8: SEC              ; 38 @ file $015638
L_02D639_M16X8: LDA $05          ; A5 05 @ file $015639
L_02D63B_M16X8: SBC $1E5D        ; ED 5D 1E @ file $01563B
L_02D63E_M16X8: CLC              ; 18 @ file $01563E
L_02D63F_M16X8: ADC #$0020       ; 69 20 00 @ file $01563F
L_02D642_M16X8: CMP #$0140       ; C9 40 01 @ file $015642
L_02D645_M16X8: BCS $02D656      ; B0 0F @ file $015645
L_02D647_M16X8: SEC              ; 38 @ file $015647
L_02D648_M16X8: LDA $08          ; A5 08 @ file $015648
L_02D64A_M16X8: SBC $1E60        ; ED 60 1E @ file $01564A
L_02D64D_M16X8: CLC              ; 18 @ file $01564D
L_02D64E_M16X8: ADC #$0020       ; 69 20 00 @ file $01564E
L_02D651_M16X8: CMP #$0120       ; C9 20 01 @ file $015651
L_02D654_M16X8: BCC $02D65B      ; 90 05 @ file $015654
L_02D656_M16X8: SEP #$20         ; E2 20 @ file $015656
L_02D658_M8X8: STZ $0E          ; 64 0E @ file $015658
L_02D65A_M8X8: RTL              ; 6B @ file $01565A
L_02D65B_M16X8: SEP #$20         ; E2 20 @ file $01565B
L_02D65D_M8X8: LDA #$81         ; A9 81 @ file $01565D
L_02D65F_M8X8: STA $0E          ; 85 0E @ file $01565F
L_02D661_M8X8: SEP #$30         ; E2 30 @ file $015661
L_02D663_M8X8: LDX $12          ; A6 12 @ file $015663
L_02D665_M8X8: BPL $02D669      ; 10 02 @ file $015665
L_02D667_M8X8: LDX #$0A         ; A2 0A @ file $015667
L_02D669_M8X8: JMP ($D66C,X)    ; 7C 6C D6 @ file $015669
L_02D933_M8X8: REP #$20         ; C2 20 @ file $015933
L_02D935_M16X8: STZ $00          ; 64 00 @ file $015935
L_02D937_M16X8: STZ $02          ; 64 02 @ file $015937
L_02D939_M16X8: STZ $0E          ; 64 0E @ file $015939
L_02D93B_M16X8: STZ $2C          ; 64 2C @ file $01593B
L_02D93D_M16X8: SEP #$20         ; E2 20 @ file $01593D
L_02D93F_M8X8: RTL              ; 6B @ file $01593F

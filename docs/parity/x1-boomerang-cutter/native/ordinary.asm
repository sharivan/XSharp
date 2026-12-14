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
L_8283A3_M8X16: REP #$20         ; C2 20 @ file $0103A3
L_8283A3_M8X8: REP #$20         ; C2 20 @ file $0103A3
L_8283A5_M16X16: STZ $00          ; 64 00 @ file $0103A5
L_8283A5_M16X8: STZ $00          ; 64 00 @ file $0103A5
L_8283A7_M16X16: STZ $02          ; 64 02 @ file $0103A7
L_8283A7_M16X8: STZ $02          ; 64 02 @ file $0103A7
L_8283A9_M16X16: STZ $0E          ; 64 0E @ file $0103A9
L_8283A9_M16X8: STZ $0E          ; 64 0E @ file $0103A9
L_8283AB_M16X16: STZ $2C          ; 64 2C @ file $0103AB
L_8283AB_M16X8: STZ $2C          ; 64 2C @ file $0103AB
L_8283AD_M16X16: SEP #$20         ; E2 20 @ file $0103AD
L_8283AD_M16X8: SEP #$20         ; E2 20 @ file $0103AD
L_8283AF_M8X16: RTL              ; 6B @ file $0103AF
L_8283AF_M8X8: RTL              ; 6B @ file $0103AF
L_8283B0_M8X8: LDX $01          ; A6 01 @ file $0103B0
L_8283B2_M8X8: JMP ($83B5,X)    ; 7C B5 83 @ file $0103B2
L_8283BF_M8X8: LDA #$02         ; A9 02 @ file $0103BF
L_8283C1_M8X8: STA $01          ; 85 01 @ file $0103C1
L_8283C3_M8X8: LDX $1F7A        ; AE 7A 1F @ file $0103C3
L_8283C6_M8X8: LDA $0BB9        ; AD B9 0B @ file $0103C6
L_8283C9_M8X8: AND #$70         ; 29 70 @ file $0103C9
L_8283CB_M8X8: ORA #$06         ; 09 06 @ file $0103CB
L_8283CD_M8X8: STA $11          ; 85 11 @ file $0103CD
L_8283CF_M8X8: STZ $30          ; 64 30 @ file $0103CF
L_8283D1_M8X8: STZ $39          ; 64 39 @ file $0103D1
L_8283D3_M8X8: STZ $3A          ; 64 3A @ file $0103D3
L_8283D5_M8X8: STZ $18          ; 64 18 @ file $0103D5
L_8283D7_M8X8: LDA #$FF         ; A9 FF @ file $0103D7
L_8283D9_M8X8: STA $10          ; 85 10 @ file $0103D9
L_8283DB_M8X8: LDA #$05         ; A9 05 @ file $0103DB
L_8283DD_M8X8: STA $16          ; 85 16 @ file $0103DD
L_8283DF_M8X8: LDA #$11         ; A9 11 @ file $0103DF
L_8283E1_M8X8: STA $37          ; 85 37 @ file $0103E1
L_8283E3_M8X8: LDA $11          ; A5 11 @ file $0103E3
L_8283E5_M8X8: ASL A            ; 0A @ file $0103E5
L_8283E6_M8X8: ASL A            ; 0A @ file $0103E6
L_8283E7_M8X8: LDA #$08         ; A9 08 @ file $0103E7
L_8283E9_M8X8: BCS $8283ED      ; B0 02 @ file $0103E9
L_8283EB_M8X8: LDA #$18         ; A9 18 @ file $0103EB
L_8283ED_M8X8: STA $38          ; 85 38 @ file $0103ED
L_8283EF_M8X8: REP #$20         ; C2 20 @ file $0103EF
L_8283F1_M16X8: LDA #$BF68       ; A9 68 BF @ file $0103F1
L_8283F4_M16X8: STA $20          ; 85 20 @ file $0103F4
L_8283F6_M16X8: LDA #$AD8A       ; A9 8A AD @ file $0103F6
L_8283F9_M16X8: STA $31          ; 85 31 @ file $0103F9
L_8283FB_M16X8: LDA $0BAD        ; AD AD 0B @ file $0103FB
L_8283FE_M16X8: STA $05          ; 85 05 @ file $0103FE
L_828400_M16X8: LDA $0BB0        ; AD B0 0B @ file $010400
L_828403_M16X8: STA $08          ; 85 08 @ file $010403
L_828405_M16X8: LDA $10          ; A5 10 @ file $010405
L_828407_M16X8: ASL A            ; 0A @ file $010407
L_828408_M16X8: ASL A            ; 0A @ file $010408
L_828409_M16X8: LDA #$0480       ; A9 80 04 @ file $010409
L_82840C_M16X8: BCS $828411      ; B0 03 @ file $01040C
L_82840E_M16X8: LDA #$FB80       ; A9 80 FB @ file $01040E
L_828411_M16X8: STA $1A          ; 85 1A @ file $010411
L_828413_M16X8: STZ $1C          ; 64 1C @ file $010413
L_828415_M16X8: SEP #$20         ; E2 20 @ file $010415
L_828417_M8X8: LDA #$01         ; A9 01 @ file $010417
L_828419_M8X8: JSL $848F07      ; 22 07 8F 84 @ file $010419
L_82841D_M8X8: JML $8280B4      ; 5C B4 80 82 @ file $01041D
L_828421_M8X8: STZ $30          ; 64 30 @ file $010421
L_828423_M8X8: LDA #$02         ; A9 02 @ file $010423
L_828425_M8X8: STA $01          ; 85 01 @ file $010425
L_828427_M8X8: INC $39          ; E6 39 @ file $010427
L_828429_M8X8: LDX $02          ; A6 02 @ file $010429
L_82842B_M8X8: JSR ($8452,X)    ; FC 52 84 @ file $01042B
L_82842E_M8X8: JSR $8538        ; 20 38 85 @ file $01042E
L_828431_M8X8: JSL $848EEA      ; 22 EA 8E 84 @ file $010431
L_828435_M8X8: JSL $8280B4      ; 22 B4 80 82 @ file $010435
L_828439_M8X8: JSL $82806E      ; 22 6E 80 82 @ file $010439
L_82843D_M8X8: BCC $828451      ; 90 12 @ file $01043D
L_82843F_M8X8: LDA $3A          ; A5 3A @ file $01043F
L_828441_M8X8: BEQ $82844A      ; F0 07 @ file $010441
L_828443_M8X8: REP #$10         ; C2 10 @ file $010443
L_828445_M8X16: LDX $0C          ; A6 0C @ file $010445
L_828447_M8X16: STZ $0028,X      ; 9E 28 00 @ file $010447
L_82844A_M8X16: DEC $0BDD        ; CE DD 0B @ file $01044A
L_82844A_M8X8: DEC $0BDD        ; CE DD 0B @ file $01044A
L_82844D_M8X16: JML $8283A3      ; 5C A3 83 82 @ file $01044D
L_82844D_M8X8: JML $8283A3      ; 5C A3 83 82 @ file $01044D
L_828451_M8X8: RTL              ; 6B @ file $010451
L_828456_M8X8: JSL $82820A      ; 22 0A 82 82 @ file $010456
L_82845A_M8X8: DEC $37          ; C6 37 @ file $01045A
L_82845C_M8X8: BNE $828478      ; D0 1A @ file $01045C
L_82845E_M8X8: LDA #$02         ; A9 02 @ file $01045E
L_828460_M8X8: STA $02          ; 85 02 @ file $010460
L_828462_M8X8: LDA #$02         ; A9 02 @ file $010462
L_828464_M8X8: STA $37          ; 85 37 @ file $010464
L_828466_M8X8: LDA $38          ; A5 38 @ file $010466
L_828468_M8X8: CMP #$10         ; C9 10 @ file $010468
L_82846A_M8X8: BCS $82846F      ; B0 03 @ file $01046A
L_82846C_M8X8: DEC A            ; 3A @ file $01046C
L_82846D_M8X8: BRA $828470      ; 80 01 @ file $01046D
L_82846F_M8X8: INC A            ; 1A @ file $01046F
L_828470_M8X8: AND #$1F         ; 29 1F @ file $010470
L_828472_M8X8: STA $38          ; 85 38 @ file $010472
L_828474_M8X8: JSL $8284F2      ; 22 F2 84 82 @ file $010474
L_828478_M8X8: RTS              ; 60 @ file $010478
L_828479_M8X8: DEC $37          ; C6 37 @ file $010479
L_82847B_M8X8: BNE $8284AC      ; D0 2F @ file $01047B
L_82847D_M8X8: LDA #$02         ; A9 02 @ file $01047D
L_82847F_M8X8: STA $37          ; 85 37 @ file $01047F
L_828481_M8X8: JSL $84A07C      ; 22 7C A0 84 @ file $010481
L_828485_M8X8: SEC              ; 38 @ file $010485
L_828486_M8X8: SBC $38          ; E5 38 @ file $010486
L_828488_M8X8: AND #$1F         ; 29 1F @ file $010488
L_82848A_M8X8: CMP #$10         ; C9 10 @ file $01048A
L_82848C_M8X8: BCC $828492      ; 90 04 @ file $01048C
L_82848E_M8X8: DEC $38          ; C6 38 @ file $01048E
L_828490_M8X8: BRA $828494      ; 80 02 @ file $010490
L_828492_M8X8: INC $38          ; E6 38 @ file $010492
L_828494_M8X8: LDA $38          ; A5 38 @ file $010494
L_828496_M8X8: AND #$1F         ; 29 1F @ file $010496
L_828498_M8X8: STA $38          ; 85 38 @ file $010498
L_82849A_M8X8: JSL $8284F2      ; 22 F2 84 82 @ file $01049A
L_82849E_M8X8: REP #$20         ; C2 20 @ file $01049E
L_8284A0_M16X8: LDA $0000        ; AD 00 00 @ file $0104A0
L_8284A3_M16X8: STA $1A          ; 85 1A @ file $0104A3
L_8284A5_M16X8: LDA $0002        ; AD 02 00 @ file $0104A5
L_8284A8_M16X8: STA $1C          ; 85 1C @ file $0104A8
L_8284AA_M16X8: SEP #$20         ; E2 20 @ file $0104AA
L_8284AC_M8X8: JSL $82820A      ; 22 0A 82 82 @ file $0104AC
L_8284B0_M8X8: LDA $0BCF        ; AD CF 0B @ file $0104B0
L_8284B3_M8X8: AND #$7F         ; 29 7F @ file $0104B3
L_8284B5_M8X8: BEQ $8284DF      ; F0 28 @ file $0104B5
L_8284B7_M8X8: LDA $3A          ; A5 3A @ file $0104B7
L_8284B9_M8X8: BNE $8284DF      ; D0 24 @ file $0104B9
L_8284BB_M8X8: REP #$10         ; C2 10 @ file $0104BB
L_8284BD_M8X16: LDX #$0BA8       ; A2 A8 0B @ file $0104BD
L_8284C0_M8X16: JSL $849C0E      ; 22 0E 9C 84 @ file $0104C0
L_8284C4_M8X16: SEP #$10         ; E2 10 @ file $0104C4
L_8284C6_M8X8: BCC $8284DF      ; 90 17 @ file $0104C6
L_8284C8_M8X8: REP #$20         ; C2 20 @ file $0104C8
L_8284CA_M16X8: LDA $08          ; A5 08 @ file $0104CA
L_8284CC_M16X8: ADC #$2000       ; 69 00 20 @ file $0104CC
L_8284CF_M16X8: STA $08          ; 85 08 @ file $0104CF
L_8284D1_M16X8: SEP #$20         ; E2 20 @ file $0104D1
L_8284D3_M8X8: LDA $39          ; A5 39 @ file $0104D3
L_8284D5_M8X8: BNE $8284DF      ; D0 08 @ file $0104D5
L_8284D7_M8X8: INC $1F94        ; EE 94 1F @ file $0104D7
L_8284DA_M8X8: LDA #$80         ; A9 80 @ file $0104DA
L_8284DC_M8X8: TSB $1F94        ; 0C 94 1F @ file $0104DC
L_8284DF_M8X8: RTS              ; 60 @ file $0104DF
L_8284E0_M8X8: REP #$10         ; C2 10 @ file $0104E0
L_8284E2_M8X16: LDA $3A          ; A5 3A @ file $0104E2
L_8284E4_M8X16: BEQ $8284EB      ; F0 05 @ file $0104E4
L_8284E6_M8X16: LDX $0C          ; A6 0C @ file $0104E6
L_8284E8_M8X16: STZ $0028,X      ; 9E 28 00 @ file $0104E8
L_8284EB_M8X16: DEC $0BDD        ; CE DD 0B @ file $0104EB
L_8284EE_M8X16: JML $8283A3      ; 5C A3 83 82 @ file $0104EE

; Recovered 65C816 code. Review M/X assumptions and indirect tables in logic.json.
; Raw bytes and exact ROM file offsets are retained for every decoded variant.
L_019A0B_M8X8: LDX $01          ; A6 01 @ file $009A0B
L_019A0D_M8X8: JMP ($9A10,X)    ; 7C 10 9A @ file $009A0D
L_019A1C_M8X8: LDA #$02         ; A9 02 @ file $009A1C
L_019A1E_M8X8: STA $01          ; 85 01 @ file $009A1E
L_019A20_M8X8: LDA #$FF         ; A9 FF @ file $009A20
L_019A22_M8X8: STA $10          ; 85 10 @ file $009A22
L_019A24_M8X8: STA $27          ; 85 27 @ file $009A24
L_019A26_M8X8: STZ $18          ; 64 18 @ file $009A26
L_019A28_M8X8: STZ $12          ; 64 12 @ file $009A28
L_019A2A_M8X8: INC $30          ; E6 30 @ file $009A2A
L_019A2C_M8X8: LDA #$80         ; A9 80 @ file $009A2C
L_019A2E_M8X8: STA $3A          ; 85 3A @ file $009A2E
L_019A30_M8X8: STZ $37          ; 64 37 @ file $009A30
L_019A32_M8X8: STZ $3F          ; 64 3F @ file $009A32
L_019A34_M8X8: LDA $09E9        ; AD E9 09 @ file $009A34
L_019A37_M8X8: AND #$30         ; 29 30 @ file $009A37
L_019A39_M8X8: ORA #$06         ; 09 06 @ file $009A39
L_019A3B_M8X8: STA $11          ; 85 11 @ file $009A3B
L_019A3D_M8X8: LDA $0B          ; A5 0B @ file $009A3D
L_019A3F_M8X8: BNE $019A5C      ; D0 1B @ file $009A3F
L_019A41_M8X8: LDA $0A          ; A5 0A @ file $009A41
L_019A43_M8X8: STA $0000        ; 8D 00 00 @ file $009A43
L_019A46_M8X8: LDA #$01         ; A9 01 @ file $009A46
L_019A48_M8X8: JSR $9AA1        ; 20 A1 9A @ file $009A48
L_019A4B_M8X8: LDA #$02         ; A9 02 @ file $009A4B
L_019A4D_M8X8: JSR $9AA1        ; 20 A1 9A @ file $009A4D
L_019A50_M8X8: LDA #$3C         ; A9 3C @ file $009A50
L_019A52_M8X8: JSL $01802B      ; 22 2B 80 01 @ file $009A52
L_019A56_M8X8: LDY #$38         ; A0 38 @ file $009A56
L_019A58_M8X8: JSL $00872F      ; 22 2F 87 00 @ file $009A58
L_019A5C_M8X8: LDA #$0B         ; A9 0B @ file $009A5C
L_019A5E_M8X8: STA $16          ; 85 16 @ file $009A5E
L_019A60_M8X8: LDA #$00         ; A9 00 @ file $009A60
L_019A62_M8X8: JSL $04B967      ; 22 67 B9 04 @ file $009A62
L_019A66_M8X8: LDA #$08         ; A9 08 @ file $009A66
L_019A68_M8X8: STA $38          ; 85 38 @ file $009A68
L_019A6A_M8X8: LDA $0B          ; A5 0B @ file $009A6A
L_019A6C_M8X8: ASL A            ; 0A @ file $009A6C
L_019A6D_M8X8: ASL A            ; 0A @ file $009A6D
L_019A6E_M8X8: TAX              ; AA @ file $009A6E
L_019A6F_M8X8: REP #$20         ; C2 20 @ file $009A6F
L_019A71_M16X8: LDA $B998,X      ; BD 98 B9 @ file $009A71
L_019A74_M16X8: STA $1A          ; 85 1A @ file $009A74
L_019A76_M16X8: LDA $B99A,X      ; BD 9A B9 @ file $009A76
L_019A79_M16X8: STA $1C          ; 85 1C @ file $009A79
L_019A7B_M16X8: LDA $09DD        ; AD DD 09 @ file $009A7B
L_019A7E_M16X8: STA $05          ; 85 05 @ file $009A7E
L_019A80_M16X8: LDA $09E0        ; AD E0 09 @ file $009A80
L_019A83_M16X8: CLC              ; 18 @ file $009A83
L_019A84_M16X8: ADC #$FFF8       ; 69 F8 FF @ file $009A84
L_019A87_M16X8: STA $08          ; 85 08 @ file $009A87
L_019A89_M16X8: LDA $09DD        ; AD DD 09 @ file $009A89
L_019A8C_M16X8: STA $3B          ; 85 3B @ file $009A8C
L_019A8E_M16X8: LDA $09E0        ; AD E0 09 @ file $009A8E
L_019A91_M16X8: STA $3D          ; 85 3D @ file $009A91
L_019A93_M16X8: LDA #$B93C       ; A9 3C B9 @ file $009A93
L_019A96_M16X8: STA $20          ; 85 20 @ file $009A96
L_019A98_M16X8: LDA #$E076       ; A9 76 E0 @ file $009A98
L_019A9B_M16X8: STA $31          ; 85 31 @ file $009A9B
L_019A9D_M16X8: JML $02D636      ; 5C 36 D6 02 @ file $009A9D
L_019AD1_M8X8: LDA $09DA        ; AD DA 09 @ file $009AD1
L_019AD4_M8X8: CMP #$2C         ; C9 2C @ file $009AD4
L_019AD6_M8X8: BNE $019ADD      ; D0 05 @ file $009AD6
L_019AD8_M8X8: LDA #$0A         ; A9 0A @ file $009AD8
L_019ADA_M8X8: STA $01          ; 85 01 @ file $009ADA
L_019ADC_M8X8: RTL              ; 6B @ file $009ADC
L_019ADD_M8X8: LDX $02          ; A6 02 @ file $009ADD
L_019ADF_M8X8: JMP ($9AE2,X)    ; 7C E2 9A @ file $009ADF
L_019AEA_M8X8: JSL $04B94A      ; 22 4A B9 04 @ file $009AEA
L_019AEE_M8X8: JSL $02D78E      ; 22 8E D7 02 @ file $009AEE
L_019AF2_M8X8: JSR $9CA0        ; 20 A0 9C @ file $009AF2
L_019AF5_M8X8: DEC $38          ; C6 38 @ file $009AF5
L_019AF7_M8X8: BEQ $019AFD      ; F0 04 @ file $009AF7
L_019AF9_M8X8: JML $02D636      ; 5C 36 D6 02 @ file $009AF9
L_019AFD_M8X8: INC $02          ; E6 02 @ file $009AFD
L_019AFF_M8X8: INC $02          ; E6 02 @ file $009AFF
L_019B01_M8X8: LDA $02          ; A5 02 @ file $009B01
L_019B03_M8X8: STA $39          ; 85 39 @ file $009B03
L_019B05_M8X8: LDA #$1E         ; A9 1E @ file $009B05
L_019B07_M8X8: STA $38          ; 85 38 @ file $009B07
L_019B09_M8X8: STZ $30          ; 64 30 @ file $009B09
L_019B0B_M8X8: LDA #$01         ; A9 01 @ file $009B0B
L_019B0D_M8X8: JSL $04B967      ; 22 67 B9 04 @ file $009B0D
L_019B11_M8X8: JML $02D636      ; 5C 36 D6 02 @ file $009B11
L_019B15_M8X8: JSR $9BE4        ; 20 E4 9B @ file $009B15
L_019B18_M8X8: JSR $9CA0        ; 20 A0 9C @ file $009B18
L_019B1B_M8X8: JSR $9C8B        ; 20 8B 9C @ file $009B1B
L_019B1E_M8X8: BCS $019B7E      ; B0 5E @ file $009B1E
L_019B20_M8X8: JSL $04B94A      ; 22 4A B9 04 @ file $009B20
L_019B24_M8X8: DEC $38          ; C6 38 @ file $009B24
L_019B26_M8X8: BEQ $019B2C      ; F0 04 @ file $009B26
L_019B28_M8X8: JML $02D636      ; 5C 36 D6 02 @ file $009B28
L_019B2C_M8X8: INC $02          ; E6 02 @ file $009B2C
L_019B2E_M8X8: INC $02          ; E6 02 @ file $009B2E
L_019B30_M8X8: LDA $02          ; A5 02 @ file $009B30
L_019B32_M8X8: STA $39          ; 85 39 @ file $009B32
L_019B34_M8X8: LDA #$26         ; A9 26 @ file $009B34
L_019B36_M8X8: STA $38          ; 85 38 @ file $009B36
L_019B38_M8X8: LDA #$40         ; A9 40 @ file $009B38
L_019B3A_M8X8: TRB $3A          ; 14 3A @ file $009B3A
L_019B3C_M8X8: REP #$10         ; C2 10 @ file $009B3C
L_019B3E_M8X16: LDA #$1B         ; A9 1B @ file $009B3E
L_019B40_M8X16: STA $0000        ; 8D 00 00 @ file $009B40
L_019B43_M8X16: LDA $0B          ; A5 0B @ file $009B43
L_019B45_M8X16: JSR $9AA1        ; 20 A1 9A @ file $009B45
L_019B48_M8X16: JML $02D636      ; 5C 36 D6 02 @ file $009B48
L_019B4C_M8X8: JSR $9BE4        ; 20 E4 9B @ file $009B4C
L_019B4F_M8X8: JSR $9CA0        ; 20 A0 9C @ file $009B4F
L_019B52_M8X8: JSR $9C8B        ; 20 8B 9C @ file $009B52
L_019B55_M8X8: BCS $019B7E      ; B0 27 @ file $009B55
L_019B57_M8X8: JSL $04B94A      ; 22 4A B9 04 @ file $009B57
L_019B5B_M8X8: DEC $38          ; C6 38 @ file $009B5B
L_019B5D_M8X8: BEQ $019B63      ; F0 04 @ file $009B5D
L_019B5F_M8X8: JML $02D636      ; 5C 36 D6 02 @ file $009B5F
L_019B63_M8X8: LDA $0B          ; A5 0B @ file $009B63
L_019B65_M8X8: BNE $019B70      ; D0 09 @ file $009B65
L_019B67_M8X8: JSR $9C17        ; 20 17 9C @ file $009B67
L_019B6A_M8X8: BCS $019B80      ; B0 14 @ file $009B6A
L_019B6C_M8X8: JML $02D636      ; 5C 36 D6 02 @ file $009B6C
L_019B70_M8X8: LDA $10DA        ; AD DA 10 @ file $009B70
L_019B73_M8X8: CMP #$00         ; C9 00 @ file $009B73
L_019B75_M8X8: BNE $019B80      ; D0 09 @ file $009B75
L_019B77_M8X8: JSR $9C53        ; 20 53 9C @ file $009B77
L_019B7A_M8X8: JML $02D636      ; 5C 36 D6 02 @ file $009B7A
L_019B7E_M8X8: STZ $3A          ; 64 3A @ file $009B7E
L_019B80_M8X8: LDA #$1B         ; A9 1B @ file $009B80
L_019B82_M8X8: STA $0000        ; 8D 00 00 @ file $009B82
L_019B85_M8X8: LDA $0B          ; A5 0B @ file $009B85
L_019B87_M8X8: ORA #$10         ; 09 10 @ file $009B87
L_019B89_M8X8: JSR $9AA1        ; 20 A1 9A @ file $009B89
L_019B8C_M8X8: LDA #$02         ; A9 02 @ file $009B8C
L_019B8E_M8X8: STA $01          ; 85 01 @ file $009B8E
L_019B90_M8X8: LDA #$06         ; A9 06 @ file $009B90
L_019B92_M8X8: STA $02          ; 85 02 @ file $009B92
L_019B94_M8X8: STA $39          ; 85 39 @ file $009B94
L_019B96_M8X8: JSL $04BE35      ; 22 35 BE 04 @ file $009B96
L_019B9A_M8X8: AND #$07         ; 29 07 @ file $009B9A
L_019B9C_M8X8: CLC              ; 18 @ file $009B9C
L_019B9D_M8X8: ADC #$0A         ; 69 0A @ file $009B9D
L_019B9F_M8X8: STA $38          ; 85 38 @ file $009B9F
L_019BA1_M8X8: INC $30          ; E6 30 @ file $009BA1
L_019BA3_M8X8: LDA #$02         ; A9 02 @ file $009BA3
L_019BA5_M8X8: JSL $04B967      ; 22 67 B9 04 @ file $009BA5
L_019BA9_M8X8: STZ $1F          ; 64 1F @ file $009BA9
L_019BAB_M8X8: LDA #$20         ; A9 20 @ file $009BAB
L_019BAD_M8X8: STA $1E          ; 85 1E @ file $009BAD
L_019BAF_M8X8: STZ $1A          ; 64 1A @ file $009BAF
L_019BB1_M8X8: STZ $1B          ; 64 1B @ file $009BB1
L_019BB3_M8X8: STZ $1C          ; 64 1C @ file $009BB3
L_019BB5_M8X8: STZ $1D          ; 64 1D @ file $009BB5
L_019BB7_M8X8: JML $02D636      ; 5C 36 D6 02 @ file $009BB7
L_019BBB_M8X8: LDA $38          ; A5 38 @ file $009BBB
L_019BBD_M8X8: BEQ $019BC8      ; F0 09 @ file $009BBD
L_019BBF_M8X8: DEC $38          ; C6 38 @ file $009BBF
L_019BC1_M8X8: JSR $9CA0        ; 20 A0 9C @ file $009BC1
L_019BC4_M8X8: JML $02D636      ; 5C 36 D6 02 @ file $009BC4
L_019BC8_M8X8: LDA $0E          ; A5 0E @ file $009BC8
L_019BCA_M8X8: BEQ $019BDF      ; F0 13 @ file $009BCA
L_019BCC_M8X8: REP #$20         ; C2 20 @ file $009BCC
L_019BCE_M16X8: LDA #$FC00       ; A9 00 FC @ file $009BCE
L_019BD1_M16X8: CMP $1C          ; C5 1C @ file $009BD1
L_019BD3_M16X8: BMI $019BD7      ; 30 02 @ file $009BD3
L_019BD5_M16X8: STA $1C          ; 85 1C @ file $009BD5
L_019BD7_M16X8: JSL $02D6F8      ; 22 F8 D6 02 @ file $009BD7
L_019BDB_M16X8: JML $02D636      ; 5C 36 D6 02 @ file $009BDB
L_019BDF_M8X8: LDA #$0A         ; A9 0A @ file $009BDF
L_019BE1_M8X8: STA $01          ; 85 01 @ file $009BE1
L_019BE3_M8X8: RTL              ; 6B @ file $009BE3
L_019CC5_M8X8: LDA #$02         ; A9 02 @ file $009CC5
L_019CC7_M8X8: STA $01          ; 85 01 @ file $009CC7
L_019CC9_M8X8: LDA $39          ; A5 39 @ file $009CC9
L_019CCB_M8X8: STA $02          ; 85 02 @ file $009CCB
L_019CCD_M8X8: JMP $9AD1        ; 4C D1 9A @ file $009CCD
L_019CD0_M8X8: JMP $9B7E        ; 4C 7E 9B @ file $009CD0
L_019F97_M8X8: STZ $0B          ; 64 0B @ file $009F97
L_019F99_M8X8: DEC $0A0D        ; CE 0D 0A @ file $009F99
L_019F9C_M8X8: JML $02D933      ; 5C 33 D9 02 @ file $009F9C
L_02D636_M16X8: REP #$20         ; C2 20 @ file $015636
L_02D636_M8X16: REP #$20         ; C2 20 @ file $015636
L_02D636_M8X8: REP #$20         ; C2 20 @ file $015636
L_02D638_M16X16: SEC              ; 38 @ file $015638
L_02D638_M16X8: SEC              ; 38 @ file $015638
L_02D639_M16X16: LDA $05          ; A5 05 @ file $015639
L_02D639_M16X8: LDA $05          ; A5 05 @ file $015639
L_02D63B_M16X16: SBC $1E5D        ; ED 5D 1E @ file $01563B
L_02D63B_M16X8: SBC $1E5D        ; ED 5D 1E @ file $01563B
L_02D63E_M16X16: CLC              ; 18 @ file $01563E
L_02D63E_M16X8: CLC              ; 18 @ file $01563E
L_02D63F_M16X16: ADC #$0020       ; 69 20 00 @ file $01563F
L_02D63F_M16X8: ADC #$0020       ; 69 20 00 @ file $01563F
L_02D642_M16X16: CMP #$0140       ; C9 40 01 @ file $015642
L_02D642_M16X8: CMP #$0140       ; C9 40 01 @ file $015642
L_02D645_M16X16: BCS $02D656      ; B0 0F @ file $015645
L_02D645_M16X8: BCS $02D656      ; B0 0F @ file $015645
L_02D647_M16X16: SEC              ; 38 @ file $015647
L_02D647_M16X8: SEC              ; 38 @ file $015647
L_02D648_M16X16: LDA $08          ; A5 08 @ file $015648
L_02D648_M16X8: LDA $08          ; A5 08 @ file $015648
L_02D64A_M16X16: SBC $1E60        ; ED 60 1E @ file $01564A
L_02D64A_M16X8: SBC $1E60        ; ED 60 1E @ file $01564A
L_02D64D_M16X16: CLC              ; 18 @ file $01564D
L_02D64D_M16X8: CLC              ; 18 @ file $01564D
L_02D64E_M16X16: ADC #$0020       ; 69 20 00 @ file $01564E
L_02D64E_M16X8: ADC #$0020       ; 69 20 00 @ file $01564E
L_02D651_M16X16: CMP #$0120       ; C9 20 01 @ file $015651
L_02D651_M16X8: CMP #$0120       ; C9 20 01 @ file $015651
L_02D654_M16X16: BCC $02D65B      ; 90 05 @ file $015654
L_02D654_M16X8: BCC $02D65B      ; 90 05 @ file $015654
L_02D656_M16X16: SEP #$20         ; E2 20 @ file $015656
L_02D656_M16X8: SEP #$20         ; E2 20 @ file $015656
L_02D658_M8X16: STZ $0E          ; 64 0E @ file $015658
L_02D658_M8X8: STZ $0E          ; 64 0E @ file $015658
L_02D65A_M8X16: RTL              ; 6B @ file $01565A
L_02D65A_M8X8: RTL              ; 6B @ file $01565A
L_02D65B_M16X16: SEP #$20         ; E2 20 @ file $01565B
L_02D65B_M16X8: SEP #$20         ; E2 20 @ file $01565B
L_02D65D_M8X16: LDA #$81         ; A9 81 @ file $01565D
L_02D65D_M8X8: LDA #$81         ; A9 81 @ file $01565D
L_02D65F_M8X16: STA $0E          ; 85 0E @ file $01565F
L_02D65F_M8X8: STA $0E          ; 85 0E @ file $01565F
L_02D661_M8X16: SEP #$30         ; E2 30 @ file $015661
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

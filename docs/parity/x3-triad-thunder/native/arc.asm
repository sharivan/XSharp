; Recovered 65C816 code. Review M/X assumptions and indirect tables in logic.json.
; Raw bytes and exact ROM file offsets are retained for every decoded variant.
L_019CD3_M8X8: LDX $01          ; A6 01 @ file $009CD3
L_019CD5_M8X8: JMP ($9CD8,X)    ; 7C D8 9C @ file $009CD5
L_019CE4_M8X8: LDA #$02         ; A9 02 @ file $009CE4
L_019CE6_M8X8: STA $01          ; 85 01 @ file $009CE6
L_019CE8_M8X8: LDA #$FF         ; A9 FF @ file $009CE8
L_019CEA_M8X8: STA $10          ; 85 10 @ file $009CEA
L_019CEC_M8X8: STA $27          ; 85 27 @ file $009CEC
L_019CEE_M8X8: STZ $18          ; 64 18 @ file $009CEE
L_019CF0_M8X8: STZ $12          ; 64 12 @ file $009CF0
L_019CF2_M8X8: LDA #$0B         ; A9 0B @ file $009CF2
L_019CF4_M8X8: STA $16          ; 85 16 @ file $009CF4
L_019CF6_M8X8: REP #$20         ; C2 20 @ file $009CF6
L_019CF8_M16X8: LDA #$E076       ; A9 76 E0 @ file $009CF8
L_019CFB_M16X8: STA $31          ; 85 31 @ file $009CFB
L_019CFD_M16X8: LDA $0B          ; A5 0B @ file $009CFD
L_019CFF_M16X8: AND #$00F0       ; 29 F0 00 @ file $009CFF
L_019D02_M16X8: BNE $019D48      ; D0 44 @ file $009D02
L_019D04_M16X8: REP #$20         ; C2 20 @ file $009D04
L_019D06_M16X8: LDA $0B          ; A5 0B @ file $009D06
L_019D08_M16X8: AND #$000F       ; 29 0F 00 @ file $009D08
L_019D0B_M16X8: BNE $019D12      ; D0 05 @ file $009D0B
L_019D0D_M16X8: LDA #$B940       ; A9 40 B9 @ file $009D0D
L_019D10_M16X8: BRA $019D15      ; 80 03 @ file $009D10
L_019D12_M16X8: LDA #$B944       ; A9 44 B9 @ file $009D12
L_019D15_M16X8: STA $20          ; 85 20 @ file $009D15
L_019D17_M16X8: SEP #$20         ; E2 20 @ file $009D17
L_019D19_M8X8: LDA #$00         ; A9 00 @ file $009D19
L_019D1B_M8X8: STA $02          ; 85 02 @ file $009D1B
L_019D1D_M8X8: STA $39          ; 85 39 @ file $009D1D
L_019D1F_M8X8: LDA #$3D         ; A9 3D @ file $009D1F
L_019D21_M8X8: JSL $01802B      ; 22 2B 80 01 @ file $009D21
L_019D25_M8X8: LDA #$1E         ; A9 1E @ file $009D25
L_019D27_M8X8: STA $38          ; 85 38 @ file $009D27
L_019D29_M8X8: INC $30          ; E6 30 @ file $009D29
L_019D2B_M8X8: STZ $3A          ; 64 3A @ file $009D2B
L_019D2D_M8X8: LDA #$40         ; A9 40 @ file $009D2D
L_019D2F_M8X8: TRB $11          ; 14 11 @ file $009D2F
L_019D31_M8X8: LDX $0B          ; A6 0B @ file $009D31
L_019D33_M8X8: LDA $B983,X      ; BD 83 B9 @ file $009D33
L_019D36_M8X8: BPL $019D42      ; 10 0A @ file $009D36
L_019D38_M8X8: AND #$7F         ; 29 7F @ file $009D38
L_019D3A_M8X8: TAX              ; AA @ file $009D3A
L_019D3B_M8X8: LDA $11          ; A5 11 @ file $009D3B
L_019D3D_M8X8: EOR #$40         ; 49 40 @ file $009D3D
L_019D3F_M8X8: STA $11          ; 85 11 @ file $009D3F
L_019D41_M8X8: TXA              ; 8A @ file $009D41
L_019D42_M8X8: JSL $04B967      ; 22 67 B9 04 @ file $009D42
L_019D46_M8X8: BRA $019DC7      ; 80 7F @ file $009D46
L_019D48_M16X8: SEP #$30         ; E2 30 @ file $009D48
L_019D4A_M8X8: LDA #$3E         ; A9 3E @ file $009D4A
L_019D4C_M8X8: JSL $01802B      ; 22 2B 80 01 @ file $009D4C
L_019D50_M8X8: LDA #$04         ; A9 04 @ file $009D50
L_019D52_M8X8: STA $02          ; 85 02 @ file $009D52
L_019D54_M8X8: STA $39          ; 85 39 @ file $009D54
L_019D56_M8X8: STZ $3A          ; 64 3A @ file $009D56
L_019D58_M8X8: STZ $30          ; 64 30 @ file $009D58
L_019D5A_M8X8: LDA #$40         ; A9 40 @ file $009D5A
L_019D5C_M8X8: TRB $11          ; 14 11 @ file $009D5C
L_019D5E_M8X8: LDA $0B          ; A5 0B @ file $009D5E
L_019D60_M8X8: AND #$0F         ; 29 0F @ file $009D60
L_019D62_M8X8: TAX              ; AA @ file $009D62
L_019D63_M8X8: LDA $B995,X      ; BD 95 B9 @ file $009D63
L_019D66_M8X8: BPL $019D70      ; 10 08 @ file $009D66
L_019D68_M8X8: AND #$7F         ; 29 7F @ file $009D68
L_019D6A_M8X8: TAX              ; AA @ file $009D6A
L_019D6B_M8X8: LDA #$40         ; A9 40 @ file $009D6B
L_019D6D_M8X8: TSB $11          ; 04 11 @ file $009D6D
L_019D6F_M8X8: TXA              ; 8A @ file $009D6F
L_019D70_M8X8: JSL $04B967      ; 22 67 B9 04 @ file $009D70
L_019D74_M8X8: LDA #$80         ; A9 80 @ file $009D74
L_019D76_M8X8: TRB $11          ; 14 11 @ file $009D76
L_019D78_M8X8: AND $10E9        ; 2D E9 10 @ file $009D78
L_019D7B_M8X8: ORA $11          ; 05 11 @ file $009D7B
L_019D7D_M8X8: STA $11          ; 85 11 @ file $009D7D
L_019D7F_M8X8: LDA $0B          ; A5 0B @ file $009D7F
L_019D81_M8X8: AND #$0F         ; 29 0F @ file $009D81
L_019D83_M8X8: TAX              ; AA @ file $009D83
L_019D84_M8X8: LDA $06B980,X    ; BF 80 B9 06 @ file $009D84
L_019D88_M8X8: ASL A            ; 0A @ file $009D88
L_019D89_M8X8: ASL A            ; 0A @ file $009D89
L_019D8A_M8X8: TAX              ; AA @ file $009D8A
L_019D8B_M8X8: REP #$20         ; C2 20 @ file $009D8B
L_019D8D_M16X8: LDA $06E18E,X    ; BF 8E E1 06 @ file $009D8D
L_019D91_M16X8: ASL A            ; 0A @ file $009D91
L_019D92_M16X8: ASL A            ; 0A @ file $009D92
L_019D93_M16X8: STA $1A          ; 85 1A @ file $009D93
L_019D95_M16X8: LDA $06E190,X    ; BF 90 E1 06 @ file $009D95
L_019D99_M16X8: ASL A            ; 0A @ file $009D99
L_019D9A_M16X8: ASL A            ; 0A @ file $009D9A
L_019D9B_M16X8: JSL $018CB3      ; 22 B3 8C 01 @ file $009D9B
L_019D9F_M16X8: STA $1C          ; 85 1C @ file $009D9F
L_019DA1_M16X8: JMP $9E4E        ; 4C 4E 9E @ file $009DA1
L_019DA4_M8X8: LDX $02          ; A6 02 @ file $009DA4
L_019DA6_M8X8: JMP ($9DA9,X)    ; 7C A9 9D @ file $009DA6
L_019DB1_M8X8: JSR $9C8B        ; 20 8B 9C @ file $009DB1
L_019DB4_M8X8: BCC $019DB9      ; 90 03 @ file $009DB4
L_019DB6_M8X8: JMP $9ED1        ; 4C D1 9E @ file $009DB6
L_019DB9_M8X8: LDA $0F          ; A5 0F @ file $009DB9
L_019DBB_M8X8: BEQ $019DBF      ; F0 02 @ file $009DBB
L_019DBD_M8X8: STZ $30          ; 64 30 @ file $009DBD
L_019DBF_M8X8: DEC $38          ; C6 38 @ file $009DBF
L_019DC1_M8X8: BEQ $019DE8      ; F0 25 @ file $009DC1
L_019DC3_M8X8: JSL $04B94A      ; 22 4A B9 04 @ file $009DC3
L_019DC7_M8X8: LDA $0B          ; A5 0B @ file $009DC7
L_019DC9_M8X8: ASL A            ; 0A @ file $009DC9
L_019DCA_M8X8: ASL A            ; 0A @ file $009DCA
L_019DCB_M8X8: TAX              ; AA @ file $009DCB
L_019DCC_M8X8: REP #$20         ; C2 20 @ file $009DCC
L_019DCE_M16X8: LDA $B989,X      ; BD 89 B9 @ file $009DCE
L_019DD1_M16X8: CLC              ; 18 @ file $009DD1
L_019DD2_M16X8: ADC $09DD        ; 6D DD 09 @ file $009DD2
L_019DD5_M16X8: STA $05          ; 85 05 @ file $009DD5
L_019DD7_M16X8: LDA $B98B,X      ; BD 8B B9 @ file $009DD7
L_019DDA_M16X8: JSL $018CB3      ; 22 B3 8C 01 @ file $009DDA
L_019DDE_M16X8: CLC              ; 18 @ file $009DDE
L_019DDF_M16X8: ADC $09E0        ; 6D E0 09 @ file $009DDF
L_019DE2_M16X8: STA $08          ; 85 08 @ file $009DE2
L_019DE4_M16X8: JML $02D636      ; 5C 36 D6 02 @ file $009DE4
L_019DE8_M8X8: INC $02          ; E6 02 @ file $009DE8
L_019DEA_M8X8: INC $02          ; E6 02 @ file $009DEA
L_019DEC_M8X8: LDA $02          ; A5 02 @ file $009DEC
L_019DEE_M8X8: STA $39          ; 85 39 @ file $009DEE
L_019DF0_M8X8: LDA #$40         ; A9 40 @ file $009DF0
L_019DF2_M8X8: TRB $11          ; 14 11 @ file $009DF2
L_019DF4_M8X8: LDA $0B          ; A5 0B @ file $009DF4
L_019DF6_M8X8: AND #$0F         ; 29 0F @ file $009DF6
L_019DF8_M8X8: TAX              ; AA @ file $009DF8
L_019DF9_M8X8: LDA $B986,X      ; BD 86 B9 @ file $009DF9
L_019DFC_M8X8: BPL $019E06      ; 10 08 @ file $009DFC
L_019DFE_M8X8: AND #$7F         ; 29 7F @ file $009DFE
L_019E00_M8X8: TAX              ; AA @ file $009E00
L_019E01_M8X8: LDA #$40         ; A9 40 @ file $009E01
L_019E03_M8X8: TSB $11          ; 04 11 @ file $009E03
L_019E05_M8X8: TXA              ; 8A @ file $009E05
L_019E06_M8X8: JSL $04B967      ; 22 67 B9 04 @ file $009E06
L_019E0A_M8X8: BRA $019DC7      ; 80 BB @ file $009E0A
L_019E0C_M8X8: JSR $9C8B        ; 20 8B 9C @ file $009E0C
L_019E0F_M8X8: BCC $019E14      ; 90 03 @ file $009E0F
L_019E11_M8X8: JMP $9ED1        ; 4C D1 9E @ file $009E11
L_019E14_M8X8: LDA $0F          ; A5 0F @ file $009E14
L_019E16_M8X8: BEQ $019E1A      ; F0 02 @ file $009E16
L_019E18_M8X8: INC $30          ; E6 30 @ file $009E18
L_019E1A_M8X8: JSL $04B94A      ; 22 4A B9 04 @ file $009E1A
L_019E1E_M8X8: LDA $0F          ; A5 0F @ file $009E1E
L_019E20_M8X8: BPL $019DC7      ; 10 A5 @ file $009E20
L_019E22_M8X8: LDA $13          ; A5 13 @ file $009E22
L_019E24_M8X8: CMP #$01         ; C9 01 @ file $009E24
L_019E26_M8X8: BNE $019DC7      ; D0 9F @ file $009E26
L_019E28_M8X8: LDA #$0A         ; A9 0A @ file $009E28
L_019E2A_M8X8: STA $01          ; 85 01 @ file $009E2A
L_019E2C_M8X8: RTL              ; 6B @ file $009E2C
L_019E2D_M8X8: JSR $9C8B        ; 20 8B 9C @ file $009E2D
L_019E30_M8X8: BCC $019E35      ; 90 03 @ file $009E30
L_019E32_M8X8: JMP $9ED1        ; 4C D1 9E @ file $009E32
L_019E35_M8X8: JSL $04B94A      ; 22 4A B9 04 @ file $009E35
L_019E39_M8X8: JSR $9E8A        ; 20 8A 9E @ file $009E39
L_019E3C_M8X8: LDA $0F          ; A5 0F @ file $009E3C
L_019E3E_M8X8: BPL $019E4E      ; 10 0E @ file $009E3E
L_019E40_M8X8: LDA $13          ; A5 13 @ file $009E40
L_019E42_M8X8: CMP #$01         ; C9 01 @ file $009E42
L_019E44_M8X8: BNE $019E4E      ; D0 08 @ file $009E44
L_019E46_M8X8: INC $02          ; E6 02 @ file $009E46
L_019E48_M8X8: INC $02          ; E6 02 @ file $009E48
L_019E4A_M8X8: LDA $02          ; A5 02 @ file $009E4A
L_019E4C_M8X8: STA $39          ; 85 39 @ file $009E4C
L_019E4E_M16X8: REP #$30         ; C2 30 @ file $009E4E
L_019E4E_M8X8: REP #$30         ; C2 30 @ file $009E4E
L_019E50_M16X16: LDA $0B          ; A5 0B @ file $009E50
L_019E52_M16X16: AND #$000F       ; 29 0F 00 @ file $009E52
L_019E55_M16X16: ASL A            ; 0A @ file $009E55
L_019E56_M16X16: ASL A            ; 0A @ file $009E56
L_019E57_M16X16: TAX              ; AA @ file $009E57
L_019E58_M16X16: LDA $B9B0,X      ; BD B0 B9 @ file $009E58
L_019E5B_M16X16: CLC              ; 18 @ file $009E5B
L_019E5C_M16X16: ADC $09DD        ; 6D DD 09 @ file $009E5C
L_019E5F_M16X16: STA $05          ; 85 05 @ file $009E5F
L_019E61_M16X16: LDA $B9B2,X      ; BD B2 B9 @ file $009E61
L_019E64_M16X16: JSL $018CB3      ; 22 B3 8C 01 @ file $009E64
L_019E68_M16X16: CLC              ; 18 @ file $009E68
L_019E69_M16X16: ADC $09E0        ; 6D E0 09 @ file $009E69
L_019E6C_M16X16: STA $08          ; 85 08 @ file $009E6C
L_019E6E_M16X16: JML $02D636      ; 5C 36 D6 02 @ file $009E6E
L_019E72_M8X8: JSL $04B94A      ; 22 4A B9 04 @ file $009E72
L_019E76_M8X8: JSR $9E8A        ; 20 8A 9E @ file $009E76
L_019E79_M8X8: LDA $0E          ; A5 0E @ file $009E79
L_019E7B_M8X8: BEQ $019E85      ; F0 08 @ file $009E7B
L_019E7D_M8X8: JSL $02D78E      ; 22 8E D7 02 @ file $009E7D
L_019E81_M8X8: JML $02D636      ; 5C 36 D6 02 @ file $009E81
L_019E85_M8X8: LDA #$0A         ; A9 0A @ file $009E85
L_019E87_M8X8: STA $01          ; 85 01 @ file $009E87
L_019E89_M8X8: RTL              ; 6B @ file $009E89
L_019ECA_M8X8: LDA #$02         ; A9 02 @ file $009ECA
L_019ECC_M8X8: STA $01          ; 85 01 @ file $009ECC
L_019ECE_M8X8: JMP $9DA4        ; 4C A4 9D @ file $009ECE
L_019ED1_M8X8: SEP #$20         ; E2 20 @ file $009ED1
L_019ED3_M8X8: LDA #$0A         ; A9 0A @ file $009ED3
L_019ED5_M8X8: STA $01          ; 85 01 @ file $009ED5
L_019ED7_M8X8: REP #$30         ; C2 30 @ file $009ED7
L_019ED9_M16X16: LDA $17          ; A5 17 @ file $009ED9
L_019EDB_M16X16: AND #$007F       ; 29 7F 00 @ file $009EDB
L_019EDE_M16X16: SEC              ; 38 @ file $009EDE
L_019EDF_M16X16: SBC #$000A       ; E9 0A 00 @ file $009EDF
L_019EE2_M16X16: TAX              ; AA @ file $009EE2
L_019EE3_M16X16: LDA $019FA0,X    ; BF A0 9F 01 @ file $009EE3
L_019EE7_M16X16: AND #$00FF       ; 29 FF 00 @ file $009EE7
L_019EEA_M16X16: STA $3B          ; 85 3B @ file $009EEA
L_019EEC_M16X16: LDX $3B          ; A6 3B @ file $009EEC
L_019EEE_M16X16: LDA $019FA0,X    ; BF A0 9F 01 @ file $009EEE
L_019EF2_M16X16: AND #$00FF       ; 29 FF 00 @ file $009EF2
L_019EF5_M16X16: CMP #$00FF       ; C9 FF 00 @ file $009EF5
L_019EF8_M16X16: BEQ $019F05      ; F0 0B @ file $009EF8
L_019EFA_M16X16: JSR $9F08        ; 20 08 9F @ file $009EFA
L_019EFD_M16X16: INC $3B          ; E6 3B @ file $009EFD
L_019EFF_M16X16: INC $3B          ; E6 3B @ file $009EFF
L_019F01_M16X16: INC $3B          ; E6 3B @ file $009F01
L_019F03_M16X16: BRA $019EEC      ; 80 E7 @ file $009F03
L_019F05_M16X16: SEP #$20         ; E2 20 @ file $009F05
L_019F07_M8X16: RTL              ; 6B @ file $009F07
L_019F97_M8X8: STZ $0B          ; 64 0B @ file $009F97
L_019F99_M8X8: DEC $0A0D        ; CE 0D 0A @ file $009F99
L_019F9C_M8X8: JML $02D933      ; 5C 33 D9 02 @ file $009F9C
L_02D636_M16X16: REP #$20         ; C2 20 @ file $015636
L_02D636_M16X8: REP #$20         ; C2 20 @ file $015636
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

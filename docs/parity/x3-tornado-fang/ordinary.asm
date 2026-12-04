; Recovered 65C816 code. Review M/X assumptions and indirect tables in logic.json.
; Raw bytes and exact ROM file offsets are retained for every decoded variant.
L_01A9F6_M8X8: LDX $01          ; A6 01 @ file $00A9F6
L_01A9F8_M8X8: JMP ($A9FB,X)    ; 7C FB A9 @ file $00A9F8
L_01AA07_M8X8: LDA #$02         ; A9 02 @ file $00AA07
L_01AA09_M8X8: STA $01          ; 85 01 @ file $00AA09
L_01AA0B_M8X8: STZ $03          ; 64 03 @ file $00AA0B
L_01AA0D_M8X8: LDA #$FF         ; A9 FF @ file $00AA0D
L_01AA0F_M8X8: STA $10          ; 85 10 @ file $00AA0F
L_01AA11_M8X8: LDA #$07         ; A9 07 @ file $00AA11
L_01AA13_M8X8: STA $27          ; 85 27 @ file $00AA13
L_01AA15_M8X8: STZ $18          ; 64 18 @ file $00AA15
L_01AA17_M8X8: LDA #$02         ; A9 02 @ file $00AA17
L_01AA19_M8X8: STA $12          ; 85 12 @ file $00AA19
L_01AA1B_M8X8: STZ $30          ; 64 30 @ file $00AA1B
L_01AA1D_M8X8: LDA $09E9        ; AD E9 09 @ file $00AA1D
L_01AA20_M8X8: ORA #$06         ; 09 06 @ file $00AA20
L_01AA22_M8X8: STA $11          ; 85 11 @ file $00AA22
L_01AA24_M8X8: LDA $0B          ; A5 0B @ file $00AA24
L_01AA26_M8X8: CMP #$81         ; C9 81 @ file $00AA26
L_01AA28_M8X8: BEQ $01AA3E      ; F0 14 @ file $00AA28
L_01AA2A_M8X8: JSL $018B99      ; 22 99 8B 01 @ file $00AA2A
L_01AA2E_M8X8: JSR $AB54        ; 20 54 AB @ file $00AA2E
L_01AA31_M8X8: LDA $0B          ; A5 0B @ file $00AA31
L_01AA33_M8X8: BNE $01AA3B      ; D0 06 @ file $00AA33
L_01AA35_M8X8: LDA #$40         ; A9 40 @ file $00AA35
L_01AA37_M8X8: TSB $00          ; 04 00 @ file $00AA37
L_01AA39_M8X8: BRA $01AA3E      ; 80 03 @ file $00AA39
L_01AA3B_M8X8: JSR $AA7F        ; 20 7F AA @ file $00AA3B
L_01AA3E_M8X8: LDA #$3C         ; A9 3C @ file $00AA3E
L_01AA40_M8X8: STA $3A          ; 85 3A @ file $00AA40
L_01AA42_M8X8: LDA #$3C         ; A9 3C @ file $00AA42
L_01AA44_M8X8: STA $37          ; 85 37 @ file $00AA44
L_01AA46_M8X8: JSR $AB9B        ; 20 9B AB @ file $00AA46
L_01AA49_M8X8: LDA #$13         ; A9 13 @ file $00AA49
L_01AA4B_M8X8: STA $16          ; 85 16 @ file $00AA4B
L_01AA4D_M8X8: LDA #$0D         ; A9 0D @ file $00AA4D
L_01AA4F_M8X8: JSL $04B967      ; 22 67 B9 04 @ file $00AA4F
L_01AA53_M8X8: STZ $29          ; 64 29 @ file $00AA53
L_01AA55_M8X8: STZ $2A          ; 64 2A @ file $00AA55
L_01AA57_M8X8: JSL $04BE4F      ; 22 4F BE 04 @ file $00AA57
L_01AA5B_M8X8: CMP #$0D         ; C9 0D @ file $00AA5B
L_01AA5D_M8X8: BEQ $01AA6A      ; F0 0B @ file $00AA5D
L_01AA5F_M8X8: CMP #$0E         ; C9 0E @ file $00AA5F
L_01AA61_M8X8: BEQ $01AA6A      ; F0 07 @ file $00AA61
L_01AA63_M8X8: REP #$20         ; C2 20 @ file $00AA63
L_01AA65_M16X8: LDA #$FD00       ; A9 00 FD @ file $00AA65
L_01AA68_M16X8: BRA $01AA6F      ; 80 05 @ file $00AA68
L_01AA6A_M8X8: REP #$20         ; C2 20 @ file $00AA6A
L_01AA6C_M16X8: LDA #$FC00       ; A9 00 FC @ file $00AA6C
L_01AA6F_M16X8: STA $3E          ; 85 3E @ file $00AA6F
L_01AA71_M16X8: LDA #$BA32       ; A9 32 BA @ file $00AA71
L_01AA74_M16X8: STA $20          ; 85 20 @ file $00AA74
L_01AA76_M16X8: LDA #$E5A5       ; A9 A5 E5 @ file $00AA76
L_01AA79_M16X8: STA $31          ; 85 31 @ file $00AA79
L_01AA7B_M16X8: JML $02D636      ; 5C 36 D6 02 @ file $00AA7B
L_01AAB6_M8X8: LDX $02          ; A6 02 @ file $00AAB6
L_01AAB8_M8X8: JMP ($AABB,X)    ; 7C BB AA @ file $00AAB8
L_01AC1D_M8X8: DEC $27          ; C6 27 @ file $00AC1D
L_01AC1F_M8X8: BNE $01AC29      ; D0 08 @ file $00AC1F
L_01AC21_M8X8: LDA #$0A         ; A9 0A @ file $00AC21
L_01AC23_M8X8: STA $01          ; 85 01 @ file $00AC23
L_01AC25_M8X8: JML $04D6E0      ; 5C E0 D6 04 @ file $00AC25
L_01AC29_M8X8: LDA #$10         ; A9 10 @ file $00AC29
L_01AC2B_M8X8: STA $30          ; 85 30 @ file $00AC2B
L_01AC2D_M8X8: LDA #$02         ; A9 02 @ file $00AC2D
L_01AC2F_M8X8: STA $0B          ; 85 0B @ file $00AC2F
L_01AC31_M8X8: LDA #$02         ; A9 02 @ file $00AC31
L_01AC33_M8X8: STA $01          ; 85 01 @ file $00AC33
L_01AC35_M8X8: LDA #$06         ; A9 06 @ file $00AC35
L_01AC37_M8X8: STA $02          ; 85 02 @ file $00AC37
L_01AC39_M8X8: STZ $03          ; 64 03 @ file $00AC39
L_01AC3B_M8X8: JSR $AB9B        ; 20 9B AB @ file $00AC3B
L_01AC3E_M8X8: LDA #$02         ; A9 02 @ file $00AC3E
L_01AC40_M8X8: JSL $04B967      ; 22 67 B9 04 @ file $00AC40
L_01AC44_M8X8: JSR $ABDC        ; 20 DC AB @ file $00AC44
L_01AC47_M8X8: JMP $AAB6        ; 4C B6 AA @ file $00AC47
L_01AC4A_M8X8: LDA #$02         ; A9 02 @ file $00AC4A
L_01AC4C_M8X8: STA $01          ; 85 01 @ file $00AC4C
L_01AC4E_M8X8: LDA #$04         ; A9 04 @ file $00AC4E
L_01AC50_M8X8: STA $02          ; 85 02 @ file $00AC50
L_01AC52_M8X8: STZ $03          ; 64 03 @ file $00AC52
L_01AC54_M8X8: LDA #$03         ; A9 03 @ file $00AC54
L_01AC56_M8X8: JSL $04B967      ; 22 67 B9 04 @ file $00AC56
L_01AC5A_M8X8: STZ $1F          ; 64 1F @ file $00AC5A
L_01AC5C_M8X8: LDA #$10         ; A9 10 @ file $00AC5C
L_01AC5E_M8X8: STA $1E          ; 85 1E @ file $00AC5E
L_01AC60_M8X8: REP #$20         ; C2 20 @ file $00AC60
L_01AC62_M16X8: LDA $1A          ; A5 1A @ file $00AC62
L_01AC64_M16X8: LSR A            ; 4A @ file $00AC64
L_01AC65_M16X8: BIT #$4000       ; 89 00 40 @ file $00AC65
L_01AC68_M16X8: BEQ $01AC6D      ; F0 03 @ file $00AC68
L_01AC6A_M16X8: ORA #$8000       ; 09 00 80 @ file $00AC6A
L_01AC6D_M16X8: STA $1A          ; 85 1A @ file $00AC6D
L_01AC6F_M16X8: LDA #$0300       ; A9 00 03 @ file $00AC6F
L_01AC72_M16X8: STA $1C          ; 85 1C @ file $00AC72
L_01AC74_M16X8: SEP #$20         ; E2 20 @ file $00AC74
L_01AC76_M8X8: JMP $AAB6        ; 4C B6 AA @ file $00AC76
L_01AC79_M8X8: STZ $0B          ; 64 0B @ file $00AC79
L_01AC7B_M8X8: DEC $0A0D        ; CE 0D 0A @ file $00AC7B
L_01AC7E_M8X8: JML $02D933      ; 5C 33 D9 02 @ file $00AC7E
L_02D636_M16X8: REP #$20         ; C2 20 @ file $015636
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
L_04D6AF_M16X8: REP #$10         ; C2 10 @ file $0256AF
L_04D6B1_M16X16: SEP #$20         ; E2 20 @ file $0256B1
L_04D6B3_M8X16: JSL $02D859      ; 22 59 D8 02 @ file $0256B3
L_04D6B7_M8X16: BNE $04D6DE      ; D0 25 @ file $0256B7
L_04D6B9_M8X16: INC $0000,X      ; FE 00 00 @ file $0256B9
L_04D6BC_M8X16: LDA #$02         ; A9 02 @ file $0256BC
L_04D6BE_M8X16: STA $000A,X      ; 9D 0A 00 @ file $0256BE
L_04D6C1_M8X16: LDA $0004        ; AD 04 00 @ file $0256C1
L_04D6C4_M8X16: STA $0016,X      ; 9D 16 00 @ file $0256C4
L_04D6C7_M8X16: LDA $0005        ; AD 05 00 @ file $0256C7
L_04D6CA_M8X16: STA $000B,X      ; 9D 0B 00 @ file $0256CA
L_04D6CD_M8X16: STZ $0018,X      ; 9E 18 00 @ file $0256CD
L_04D6D0_M8X16: REP #$20         ; C2 20 @ file $0256D0
L_04D6D2_M16X16: LDA $0000        ; AD 00 00 @ file $0256D2
L_04D6D5_M16X16: STA $0005,X      ; 9D 05 00 @ file $0256D5
L_04D6D8_M16X16: LDA $0002        ; AD 02 00 @ file $0256D8
L_04D6DB_M16X16: STA $0008,X      ; 9D 08 00 @ file $0256DB
L_04D6DE_M16X16: PLP              ; 28 @ file $0256DE
L_04D6DE_M8X16: PLP              ; 28 @ file $0256DE
L_04D6DF_M8X8: RTL              ; 6B @ file $0256DF
L_04D6E0_M8X8: PHP              ; 08 @ file $0256E0
L_04D6E1_M8X8: LDA #$23         ; A9 23 @ file $0256E1
L_04D6E3_M8X8: JSL $018000      ; 22 00 80 01 @ file $0256E3
L_04D6E7_M8X8: REP #$20         ; C2 20 @ file $0256E7
L_04D6E9_M16X8: LDA $05          ; A5 05 @ file $0256E9
L_04D6EB_M16X8: STA $0000        ; 8D 00 00 @ file $0256EB
L_04D6EE_M16X8: LDA $08          ; A5 08 @ file $0256EE
L_04D6F0_M16X8: STA $0002        ; 8D 02 00 @ file $0256F0
L_04D6F3_M16X8: LDA #$0508       ; A9 08 05 @ file $0256F3
L_04D6F6_M16X8: STA $0004        ; 8D 04 00 @ file $0256F6
L_04D6F9_M16X8: BRA $04D6AF      ; 80 B4 @ file $0256F9
